using UnityEngine;
using CD.Core;
using Cysharp.Threading.Tasks;

public class PortraitManager : MonoSingleton<PortraitManager>
{
    [SerializeField] private Camera m_PortraitCamera;
    [SerializeField] private Transform m_SpawnPoint;
    [SerializeField] private RenderTexture m_TargetRT;

    private GameObject m_CurrentPreviewObj;
    private SPUM_Costume m_CurrentCostume;

    public async UniTask InitAsync()
    {
        // 1. 카메라 및 스튜디오 자동 설정 (없을 경우 생성)
        if (m_PortraitCamera == null)
        {
            GameObject studio = new GameObject("PortraitStudio");
            studio.transform.position = new Vector3(-1000, -1000, 0); // 맵에서 아주 먼 곳
            
            GameObject camGo = new GameObject("PortraitCamera");
            camGo.transform.SetParent(studio.transform);
            camGo.transform.localPosition = new Vector3(0, 0, -10);
            
            m_PortraitCamera = camGo.AddComponent<Camera>();
            m_PortraitCamera.orthographic = true;
            m_PortraitCamera.orthographicSize = 1.0f; // 캐릭터 상체 위주로 찍기 위함
            m_PortraitCamera.clearFlags = CameraClearFlags.SolidColor;
            m_PortraitCamera.backgroundColor = new Color(0, 0, 0, 0); // 배경 투명
            
            // 전용 레이어 설정 (필요시)
            // m_PortraitCamera.cullingMask = 1 << LayerMask.NameToLayer("Portrait");

            m_SpawnPoint = new GameObject("SpawnPoint").transform;
            m_SpawnPoint.SetParent(studio.transform);
            m_SpawnPoint.localPosition = Vector3.zero;
        }

        // 2. 렌더 텍스트 로드 및 연결
        if (m_TargetRT == null)
        {
            m_TargetRT = await ResourcesSystem.Instance.LoadResourceAsync<RenderTexture>("Data/UI/RT_CharacterPortrait");
        }
        m_PortraitCamera.targetTexture = m_TargetRT;
    }

    public async UniTask UpdatePortrait(TamaData _data)
    {
        if (_data == null) return;

        // 1. 아직 프리팹이 없다면 생성 (기본 SPUM 프리팹 사용)
        if (m_CurrentPreviewObj == null)
        {
            var prefab = await ResourcesSystem.Instance.LoadResourceAsync<GameObject>("Prefabs/Tama/Tama_Base.prefab");
            m_CurrentPreviewObj = Instantiate(prefab, m_SpawnPoint);
            m_CurrentPreviewObj.transform.localPosition = new Vector3(0, -0.3f, 0); // 위치 보정
            m_CurrentCostume = m_CurrentPreviewObj.GetComponentInChildren<SPUM_Costume>();
            
            // 애니메이션 정지 (이미지만 보여주기 위해)
            var animator = m_CurrentPreviewObj.GetComponentInChildren<Animator>();
            if (animator != null) animator.enabled = false;
        }

        // 2. DNA 외형 적용
        if (m_CurrentCostume != null)
        {
            await m_CurrentCostume.SetVisualDNA(_data.VisualDNA);
        }
    }
}
