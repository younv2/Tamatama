using UnityEngine;
using CD.Core;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Linq;
using System.Threading;

public class TamaManager : Singleton<TamaManager>, IInitializable
{
    private List<TamaObject> m_TamaList = new();
    private Transform m_TamaRoot;
    private bool m_IsInit = false;
    public bool IsInit => m_IsInit;

    private CancellationTokenSource m_Cts = new();
    private GameObject m_TamaPrefab;

    public async UniTask InitAsync()
    {
        // 타마들이 모여있을 루트 오브젝트 생성
        m_TamaRoot = new GameObject("TamaRoot").transform;
        Object.DontDestroyOnLoad(m_TamaRoot);

        // 초기 소환 (이미 저장된 캐릭터들)
        SpawnAllCharacters();

        m_IsInit = true;
        CDLogger.Log("TamaManager 초기화 완료", CDLogType.System);
        await UniTask.CompletedTask;
        m_TamaPrefab = ResourcesSystem.Instance.LoadResource<GameObject>("Prefabs/CharacterBase/Base.prefab");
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
        
        GameObject go = GameObject.Instantiate(m_TamaPrefab);
        go.transform.SetParent(m_TamaRoot);
        
        // [수정] 안전한 스폰 위치 찾기
        go.transform.position = GetRandomWalkablePos();
        
        TamaObject tama = go.AddComponent<TamaObject>();
        tama.Init(_data);
        
        m_TamaList.Add(tama);
    }

    private Vector3 GetRandomWalkablePos()
    {
        int retryLimit = 20;
        while (retryLimit > 0)
        {
            Vector3 randomPos = new Vector3(Random.Range(-5f, 5f), Random.Range(-5f, 5f), 0);
            Vector2Int cell = GridManager.Instance.WorldToCell(randomPos);
            
            if (GridManager.Instance.IsWalkable(cell))
            {
                return GridManager.Instance.CellToWorld(cell);
            }
            retryLimit--;
        }
        return Vector3.zero; // 최후의 수단으로 중앙 반환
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

                // 아주 가까운 타마를 찾았다면 즉시 반환 (최적화)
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
