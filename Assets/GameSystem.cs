using UnityEngine;
using CD.Core;
public class GameSystem : MonoSingleton<GameSystem>
{
    private async void Start()
    {
#if UNITY_EDITOR

        if(SoundManager.Instance.IsInit) 
            return;
        CDLogger.Log("[GameSystem] 초기화되지 않은 매니저들을 강제 부팅합니다. (Editor Only)",CDLogType.System);
        await SoundManager.Instance.InitAsync();
        await UIManager.Instance.InitAsync();
#endif
    }
}
