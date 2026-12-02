using CD.Core;
using Cysharp.Threading.Tasks;

public class DataManager : Singleton<DataManager>, IInitializable
{
    private GameData m_GameData = new();
    private PlayerData m_PlayerData;

    public GameData GameData => m_GameData;
    public PlayerData PlayerData => m_PlayerData;

    public bool IsInit { get; private set; }
    
    private bool m_IsDirty = false; // 저장이 필요한 상태인지 여부
    private bool m_IsEventSubscribed = false;

    public async UniTask InitAsync()
    {
        if (IsInit) return;

        m_PlayerData = SaveManager.Instance.LoadData<PlayerData>("PlayerData");
        if (m_PlayerData == null) m_PlayerData = new PlayerData();

        await m_GameData.InitAsync();

        if (PlayerService.HasPendingServerUser)
            PlayerService.ApplyPendingServerUser(m_PlayerData);
        
        // [중요] 게임 데이터가 로드된 후 모든 캐릭터 스탯 강제 리프레시
        if (m_PlayerData != null && m_PlayerData.Characters != null)
        {
            foreach (var tama in m_PlayerData.Characters)
            {
                tama.RefreshAfterLoad(); // 새로운 복구 메서드 호출
            }
        }

        m_PlayerData.Init();
        
        SubscribeSaveEvents();

        IsInit = true;
    }

    private void SubscribeSaveEvents()
    {
        if (m_IsEventSubscribed) return;

        EventBus.Subscribe<InventoryUpdateEvent>(OnDataChanged);
        EventBus.Subscribe<HatchCompleteEvent>(OnDataChanged);
        m_IsEventSubscribed = true;
    }

    public void Shutdown()
    {
        if (!m_IsEventSubscribed) return;

        EventBus.Unsubscribe<InventoryUpdateEvent>(OnDataChanged);
        EventBus.Unsubscribe<HatchCompleteEvent>(OnDataChanged);
        m_IsEventSubscribed = false;
    }

    private void OnDataChanged<T>(T _event)
    {
        RequestSave();
    }

    /// <summary>
    /// 저장 요청을 보냅니다. (프레임 끝에 한 번만 실행되도록 최적화됨)
    /// </summary>
    public void RequestSave()
    {
        if (m_IsDirty) return;

        m_IsDirty = true;
        SaveInternalAsync().Forget();
    }

    private async UniTaskVoid SaveInternalAsync()
    {
        // 프레임 끝까지 기다려 중복 저장을 방지
        await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
        
        SaveData();
        m_IsDirty = false;
    }

    public void SaveData()
    {
        if (m_PlayerData == null) return;
        
        SaveManager.Instance.SaveData("PlayerData", m_PlayerData);
        CDLogger.Log("[DataManager] 데이터 변경 감지: 자동 저장 완료", CDLogType.System);
    }
    
}
