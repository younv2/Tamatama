
using CD.Core;
using Cysharp.Threading.Tasks;

public class DataManager : Singleton<DataManager>, IInitializable
{
    private GameData m_GameData = new();
    private PlayerData m_PlayerData = new();

    public bool IsInit { get; private set; }

    public UniTask InitAsync()
    {
        m_GameData.Init();
        m_PlayerData.Init();
        return UniTask.CompletedTask;
    }
}

