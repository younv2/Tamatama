using UnityEngine;
using CD.Core;
using Cysharp.Threading.Tasks;

public class GameSystem : MonoSingleton<GameSystem>
{
    private bool m_IsInit;
    public bool IsInit => m_IsInit;

    private async void Start()
    {
        await CheckInitAsync();
        UILoader.Load();
    }

    public async UniTask CheckInitAsync()
    {
        if (m_IsInit)
            return;

        if (SoundManager.Instance.IsInit && UIManager.Instance.IsInit)
        {
            m_IsInit = true;
            return;
        }

        CDLogger.Log("[GameSystem] 핵심 매니저들을 부팅합니다.", CDLogType.System);

        // 상호 의존성이 있는 핵심 매니저들은 순차적으로 초기화
        await ResourcesSystem.Instance.InitAsync();
        await SoundManager.Instance.InitAsync();
        UIGuideManager.Instance.Init();
        await UIManager.Instance.InitAsync();
        await SaveManager.Instance.InitAsync(); // DataManager보다 먼저 초기화되어야 함
        await DataManager.Instance.InitAsync();
        
        // 데이터가 로드된 후 스토리/기록 매니저 부팅
        await DialogueManager.Instance.InitAsync();
        await QuestManager.Instance.InitAsync();
        await VillageHistoryManager.Instance.InitAsync();

        await TimeManager.Instance.InitAsync();

        // HatchSystem은 DataManager가 완료된 후에 안전하게 실행
        await HatchSystem.Instance.InitAsync();
        
        // 맵, 그리드, 던전 시스템 초기화
        await GridManager.Instance.InitAsync();
        await DungeonManager.Instance.InitAsync();
        
        // Floating Text 매니저 초기화
        await FloatingTextManager.Instance.Init();

        // Tama들을 맵에 소환 (초상화 시스템 포함)
        await TamaManager.Instance.InitAsync();

        m_IsInit = true;
    }

    private void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 인간 알 추가 (테스트용)
            PlayerInventoryUtil.AddItem("NormalHumanEgg", 1);
            CDLogger.Log("인간 알(human_egg_01) 1개가 추가되었습니다. (Space Bar)", CDLogType.Gameplay);
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            // 던전 시뮬레이션 테스트
            var dungeons = DungeonManager.Instance.GetAllDungeons();
            if (dungeons.Count > 0)
            {
                var party = DataManager.Instance.PlayerData.Characters;
                if (party.Count > 0)
                {
                    // 최대 4명까지만 파티 구성 (글로벌 설정 반영)
                    int maxSize = DataManager.Instance.GameData.GlobalConfigSettingData.MaxDungeonPartySize;
                    var testParty = party.GetRange(0, Mathf.Min(maxSize, party.Count));
                    
                    // 연출 포함 탐험 시작
                    DungeonManager.Instance.StartExpeditionAsync(dungeons[0], testParty).Forget();
                }
                else
                {
                    CDLogger.LogWarning("던전에 보낼 타마가 없습니다!");
                }
            }
        }
#endif
    }

    private void OnDestroy()
    {
        DataManager.Instance.Shutdown();
    }

    private void OnApplicationPause(bool _isPaused)
    {
        if (!_isPaused)
        {
            if (TimeManager.Instance != null)
            {
                TimeManager.Instance.SyncTime();
            }

            // 앱으로 돌아왔을 때 부화 완료된 알이 있는지 즉시 체크
            if (HatchSystem.Instance != null)
            {
                HatchSystem.Instance.CheckAllHatchingProgress();
            }
        }
    }
}
