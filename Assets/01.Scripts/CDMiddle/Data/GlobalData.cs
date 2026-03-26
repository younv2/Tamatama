

public static class SceneName 
{
    public const string LoadingScene = "LoadingScene";
}
public enum HatchState
{
    Empty,
    Locked,
    Hatching,
    EndHatch
}
public enum GNBType
{
    None = -1,
    Building,
    Tama,
    HatchStation,
    Shop,
    Inventory
}
public enum CanvasType
{
    HUD = 1000,
    HUD_Overlay = 1100,
    GNB = 2000,
    GNB_Overlay = 2100,
    System_Overlay = 9020,
    Fade = 9030,
    Loading = 9200,
}

