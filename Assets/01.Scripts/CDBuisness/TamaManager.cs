using UnityEngine;
using CD.Core;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Linq;
using System.Threading;

namespace CD.Core
{
    public class TamaManager : Singleton<TamaManager>, IInitializable
    {
        private List<TamaObject> m_TamaList = new();
        private Transform m_TamaRoot;
        private bool m_IsInit = false;
        public bool IsInit => m_IsInit;

        private CancellationTokenSource m_Cts = new();
        private GameObject m_TamaPrefab;

        private Camera m_PortraitCamera;
        private Transform m_SpawnPoint;
        private RenderTexture m_TargetRT;
        private GameObject m_CurrentPreviewObj;
        private SPUM_Costume m_CurrentCostume;

        public RenderTexture PortraitRT => m_TargetRT;

        public async UniTask InitAsync()
        {
            // 1. 타마들이 모여있을 루트 오브젝트 생성
            m_TamaRoot = new GameObject("TamaRoot").transform;
            Object.DontDestroyOnLoad(m_TamaRoot);

            // 2. 프리랩을 '먼저' 비동기로 로드합니다.
            m_TamaPrefab = await ResourcesSystem.Instance.LoadResourceAsync<GameObject>("Prefabs/Tama/Base.prefab");
            
            if (m_TamaPrefab == null)
            {
                CDLogger.LogError("[TamaManager] 타마 프리랩 로드 실패! 'Prefabs/Tama/Base.prefab' 경로를 확인하세요.");
                return;
            }

            // 3. 초상화 스튜디오 초기화
            await InitPortraitStudioAsync();

            // 4. GridManager가 준비될 때까지 대기 (좌표 계산 때문)
            while (GridManager.Instance == null || !GridManager.Instance.IsInit)
            {
                await UniTask.Yield();
            }

            // 5. 초기 소환 (로드된 프리랩 사용)
            SpawnAllCharacters();

            // [추가] 모든 타마 초상화 미리 캡처 (백그라운드)
            PreCaptureAllPortraitsAsync().Forget();

            m_IsInit = true;
            CDLogger.Log("TamaManager 초기화 완료", CDLogType.System);
        }

        private async UniTask PreCaptureAllPortraitsAsync()
        {
            if (DataManager.Instance.PlayerData == null) return;
            
            var characters = DataManager.Instance.PlayerData.Characters;
            foreach (var data in characters)
            {
                // 자주 사용되는 얼굴/전신 미리 캡처
                await GetPortraitSpriteAsync(data, PortraitViewType.Face);
                await GetPortraitSpriteAsync(data, PortraitViewType.Full);
            }
        }

        private async UniTask InitPortraitStudioAsync()
        {
            if (m_PortraitCamera == null)
            {
                GameObject studio = new GameObject("PortraitStudio");
                studio.transform.position = new Vector3(-1000, -1000, 0); 
                Object.DontDestroyOnLoad(studio);
                
                GameObject camGo = new GameObject("PortraitCamera");
                camGo.transform.SetParent(studio.transform);
                camGo.transform.localPosition = new Vector3(0, 0.45f, -10); 
                
                m_PortraitCamera = camGo.AddComponent<Camera>();
                m_PortraitCamera.orthographic = true;
                m_PortraitCamera.orthographicSize = 1.0f; 
                m_PortraitCamera.clearFlags = CameraClearFlags.SolidColor;
                m_PortraitCamera.backgroundColor = new Color(0, 0, 0, 0); 
                
                // 조명 설정
                GameObject lightGo = new GameObject("PortraitLight");
                lightGo.transform.SetParent(studio.transform);
                lightGo.transform.localPosition = new Vector3(0, 5, -5);
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.2f;

                m_SpawnPoint = new GameObject("SpawnPoint").transform;
                m_SpawnPoint.SetParent(studio.transform);
                m_SpawnPoint.localPosition = Vector3.zero;
            }


            m_TargetRT = new RenderTexture(512, 512, 16, RenderTextureFormat.ARGB32);
            m_TargetRT.name = "RT_CharacterPortrait_Dynamic";
            m_PortraitCamera.targetTexture = m_TargetRT;
        }

        private Dictionary<string, Sprite> m_PortraitCache = new();
        private SemaphoreSlim m_PortraitLock = new SemaphoreSlim(1, 1);

        /// <summary>
        /// 특정 타마의 초상화를 스프라이트로 캡처하여 반환합니다.
        /// </summary>
        public async UniTask<Sprite> GetPortraitSpriteAsync(TamaData _data, PortraitViewType _viewType)
        {
            if (_data == null) return null;

            // 1. 캐시 확인 (타마 ID + 뷰 타입 조합)
            string cacheKey = $"{_data.TamaId}_{_viewType}";
            if (m_PortraitCache.TryGetValue(cacheKey, out var cachedSprite))
            {
                return cachedSprite;
            }

            // 촬영소 자물쇠 걸기 (한 번에 한 명만 촬영 가능)
            await m_PortraitLock.WaitAsync();

            try
            {
                // 1-1. 락 획득 대기 중에 이미 다른 요청으로 생성되었는지 재확인
                if (m_PortraitCache.TryGetValue(cacheKey, out cachedSprite))
                {
                    return cachedSprite;
                }

                // 2. 뷰 타입에 따른 카메라 세팅
                float targetZoom = 0.5f;
                Vector3 targetPos = new Vector3(0, 0.5f, -10);

                switch (_viewType)
                {
                    case PortraitViewType.Face:
                        targetZoom = 0.45f; // 얼굴 근접
                        targetPos = new Vector3(0, 0.95f, -10);
                        break;
                    case PortraitViewType.Full:
                        targetZoom = 1f; // 전신
                        targetPos = new Vector3(0.11f, 0.35f, -10);
                        break;
                }

                m_PortraitCamera.orthographicSize = targetZoom;
                m_PortraitCamera.transform.localPosition = targetPos;

                // 3. 렌더링 업데이트 (비주얼 교체)
                await SetupStudioTamaAsync(_data);

                // 4. 수동 렌더링 (즉시 갱신 - WaitForEndOfFrame 제거로 성능 향상)
                m_PortraitCamera.Render();

                // 5. RenderTexture를 Texture2D로 변환
                RenderTexture.active = m_TargetRT;
                Texture2D tex = new Texture2D(m_TargetRT.width, m_TargetRT.height, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, m_TargetRT.width, m_TargetRT.height), 0, 0);
                tex.Apply();
                RenderTexture.active = null;

                // 6. 스프라이트 생성 및 캐싱
                Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                m_PortraitCache[cacheKey] = sprite;

                return sprite;
            }
            finally
            {
                m_PortraitLock.Release();
            }
        }

        public async UniTask SetupStudioTamaAsync(TamaData _data)
        {
            if (_data == null) return;

            if (m_CurrentPreviewObj == null)
            {
                m_CurrentPreviewObj = Object.Instantiate(m_TamaPrefab, m_SpawnPoint);
                m_CurrentPreviewObj.transform.localPosition = Vector3.zero;
                m_CurrentCostume = m_CurrentPreviewObj.GetComponentInChildren<SPUM_Costume>();
                
                var animator = m_CurrentPreviewObj.GetComponentInChildren<Animator>();
                if (animator != null) animator.enabled = false;
            }

            if (m_CurrentCostume != null)
            {
                await m_CurrentCostume.SetVisualDNA(_data.VisualDNA);
            }
        }

        public void SpawnAllCharacters()
        {
            if (DataManager.Instance.PlayerData == null) return;

            var characters = DataManager.Instance.PlayerData.Characters;
            foreach (var data in characters)
            {
                SpawnTama(data);
            }
        }

        public void SpawnTama(TamaData _data)
        {
            if (m_TamaPrefab == null)
            {
                CDLogger.LogError("[TamaManager] SpawnTama 실패: 프리랩이 로드되지 않았습니다.");
                return;
            }

            GameObject go = GameObject.Instantiate(m_TamaPrefab);
            go.transform.SetParent(m_TamaRoot);
            
            // 안전한 스폰 위치 찾기
            go.transform.position = GetRandomWalkablePos();
            
            TamaObject tama = go.AddComponent<TamaObject>();
            tama.Init(_data);
            
            m_TamaList.Add(tama);

            // [추가] 인구수 변동 알림
            ProfileSystem.OnPopulationChanged?.Invoke();

            // [추가] 새로 소환된 타마 초상화 미리 캡처
            GetPortraitSpriteAsync(_data, PortraitViewType.Face).Forget();
            GetPortraitSpriteAsync(_data, PortraitViewType.Full).Forget();
        }

        /// <summary>
        /// 특정 타마를 월드에서 제거하고 데이터에서도 삭제합니다.
        /// </summary>
        public void DespawnTama(string _tamaId)
        {
            var tamaObj = m_TamaList.FirstOrDefault(x => x.Data.TamaId == _tamaId);
            if (tamaObj != null)
            {
                m_TamaList.Remove(tamaObj);
                Object.Destroy(tamaObj.gameObject);
            }

            // 데이터에서도 삭제
            DataManager.Instance.PlayerData.Characters.RemoveAll(x => x.TamaId == _tamaId);
            
            // [추가] 인구수 변동 알림
            ProfileSystem.OnPopulationChanged?.Invoke();
        }

        private Vector3 GetRandomWalkablePos()
        {
            int retryLimit = 30;
            while (retryLimit > 0)
            {
                // 임시 범위 (-8 ~ 8)
                Vector3 randomPos = new Vector3(Random.Range(-8f, 8f), Random.Range(-8f, 8f), 0);
                Vector2Int cell = GridManager.Instance.WorldToCell(randomPos);
                
                if (GridManager.Instance.IsWalkable(cell))
                {
                    return GridManager.Instance.CellToWorld(cell);
                }
                retryLimit--;
            }
            
            // 정 실패하면 (0,0) 근처에서 찾음
            return GridManager.Instance.CellToWorld(GridManager.Instance.GetNearestWalkableCell(Vector2Int.zero, 10));
        }

        public List<TamaObject> GetTamaObjects(List<TamaData> _dataList)
        {
            var ids = _dataList.Select(d => d.TamaId).ToList();
            return m_TamaList.Where(t => ids.Contains(t.Data.TamaId)).ToList();
        }

        /// <summary>
        /// 여러 타마를 동시에 특정 위치로 이동시킵니다.
        /// </summary>
        public async UniTask MoveTamasToAsync(List<TamaObject> _tamas, Vector3 _targetPos)
        {
            var tasks = _tamas.Select(t => t.MoveToAsync(_targetPos, m_Cts.Token));
            await UniTask.WhenAll(tasks);
        }

        /// <summary>
        /// 특정 좌표 근처에 있는 가장 가까운 타마를 반환합니다. (물리 콜라이더 미사용)
        /// </summary>
        public TamaObject GetTamaAtPosition(Vector3 _worldPos, float _radius = 0.5f)
        {
            TamaObject closest = null;
            float minDistance = _radius;

            foreach (var tama in m_TamaList)
            {
                if (tama == null || !tama.gameObject.activeInHierarchy) continue;

                float dist = Vector2.Distance(_worldPos, tama.transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    closest = tama;

                    if (minDistance < 0.1f) break;
                }
            }
            return closest;
        }

        public void ClearAll()
        {
            foreach (var tama in m_TamaList)
            {
                if (tama != null) Object.Destroy(tama.gameObject);
            }
            m_TamaList.Clear();
        }
    }
}
