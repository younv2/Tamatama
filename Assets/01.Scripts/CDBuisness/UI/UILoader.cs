using CD.Core;
using CD.Core.UGUI;
using CD.Core.UIToolkit;
using CD.Buisness.UI;
using Cysharp.Threading.Tasks;
using UnityEngine;

public static class UILoader
{
    public static async UniTask LoadAsync()
    {
        // 1. 기존 uGUI 로드
        UIManager.Instance.ShowUI<HUD>(CanvasType.HUD);
        
        // (uGUI GNB는 이제 UIT로 대체될 것이므로 주석 처리하거나 제거)
        // UIManager.Instance.ShowUI<GlobalNavigationBar>(CanvasType.GNB);

        // 2. 신규 UI Toolkit 로드
        // 예: GNB_UIT 소환 (상주형 UI로 소환)
        await UIManager_UIT.Instance.ShowUIAsync<GlobalNavigationBar_UIT>(CanvasType.GNB);
        
        CDLogger.Log("모든 초기 UI 로드 완료 (Hybrid)", CDLogType.UI);
    }
}
