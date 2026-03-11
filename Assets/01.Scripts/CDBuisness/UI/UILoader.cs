
using CD.Core;
using UnityEngine;

public static class UILoader
{
    public static void Load()
    {
        UIManager.Instance.ShowUI<HUD>(CanvasType.HUD);
        UIManager.Instance.ShowUI<GlobalNavigationBar>(CanvasType.GNB);
    }
}
