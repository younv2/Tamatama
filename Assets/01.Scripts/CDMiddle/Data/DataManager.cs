
using CD.Core;
using Cysharp.Threading.Tasks;

public class DataManager : Singleton<DataManager>, IInitializable
{
    private GameData m_GameData = new();
    private PlayerData m_PlayerData;

    public GameData GameData => m_GameData;
    public PlayerData PlayerData => m_PlayerData;

    public bool IsInit { get; private set; }

    public UniTask InitAsync()
    {
        m_PlayerData = SaveManager.Instance.LoadData<PlayerData>("PlayerData");

        m_GameData.Init();
        m_PlayerData.Init();

        return UniTask.CompletedTask;
    }
    public void SaveData()
    {
        SaveManager.Instance.SaveData("PlayerData", m_PlayerData);
    }

}

