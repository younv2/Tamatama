using UnityEngine;
using CD.Core;
using Cysharp.Threading.Tasks;

public class GameSystem : MonoSingleton<GameSystem>
{
    private async void Start()
    {
#if UNITY_EDITOR
        await CheckInitAsync();
#endif
        UILoader.Load();
    }

    public async UniTask CheckInitAsync()
    {
        if (SoundManager.Instance.IsInit)
            return;

        CDLogger.Log("[GameSystem] 초기화되지 않은 매니저들을 강제 부팅합니다. (Editor Only)", CDLogType.System);

        SoundManager.Instance.InitAsync().Forget();
        UIManager.Instance.InitAsync().Forget();
        DataManager.Instance.InitAsync().Forget();
        TimeManager.Instance.InitAsync().Forget();

        SaveManager.Instance.InitAsync().Forget();

        await HatchSystem.Instance.InitAsync();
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

