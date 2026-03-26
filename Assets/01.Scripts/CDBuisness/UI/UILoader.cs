using CD.Core;
using CD.Core.UGUI;
using CD.Core.UIToolkit;
using Cysharp.Threading.Tasks;
using UnityEngine;

public static class UILoader
{
    public static async UniTask LoadAsync()
    {
        // 1. HUD 로드 (UI Toolkit 버전)
        await CD.Core.UIToolkit.UIManager.Instance.ShowUIAsync<HUD>(CanvasType.HUD);
        
        // 2. GNB 로드
        await CD.Core.UIToolkit.UIManager.Instance.ShowUIAsync<GlobalNavigationBar>(CanvasType.GNB);
        
        CDLogger.Log("모든 초기 UI 로드 완료 (Hybrid)", CDLogType.UI);
    }
}
