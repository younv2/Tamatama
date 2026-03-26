using UnityEngine;
using CD.Core;
using CD.Core.UGUI;
using CD.Core.UIToolkit;
using Cysharp.Threading.Tasks;

public class GameSystem : MonoSingleton<GameSystem>
{
    private async void Start()
    {
#if UNITY_EDITOR
        await CheckInitAsync();
#endif
        await UILoader.LoadAsync();
    }

    public async UniTask CheckInitAsync()
    {
        if (SoundManager.Instance.IsInit)
            return;

        CDLogger.Log("[GameSystem] 초기화되지 않은 매니저들을 강제 부팅합니다. (Editor Only)", CDLogType.System);

        // 상호 의존성이 있는 핵심 매니저들은 순차적으로 초기화
        await SoundManager.Instance.InitAsync();
        await CD.Core.UGUI.UIManager.Instance.InitAsync();
        await CD.Core.UIToolkit.UIManager.Instance.InitAsync(); // UI Toolkit 매니저 초기화 추가
        await SaveManager.Instance.InitAsync();
 // DataManager보다 먼저 초기화되어야 함
        await DataManager.Instance.InitAsync();
        await TimeManager.Instance.InitAsync();

        // HatchSystem은 DataManager가 완료된 후에 안전하게 실행
        await HatchSystem.Instance.InitAsync();
        
        // 맵 및 그리드 시스템 초기화
        await GridManager.Instance.InitAsync();
        
        // Tama들을 맵에 소환
        await TamaManager.Instance.InitAsync();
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

