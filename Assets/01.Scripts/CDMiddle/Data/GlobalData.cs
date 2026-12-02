

public static class SceneName 
{
    public const string LoadingScene = "LoadingScene";
}

public static class GlobalData
{
    // 핵심 시스템 ID
    public static class ID
    {
        public const string Gold = "Gold";
        public const string Diamond = "Diamond";
        public const string HatchStation = "HatchStation";
        public const string HumanEgg = "human_egg_01";
        public const string HUD_Dungeon = "HUD_Dungeon";
        
        public const string Feature_Hatch = "Feature_Hatch";
        public const string Feature_Dungeon = "Feature_Dungeon";
        public const string Feature_Market = "Feature_Market";
        
    }

    // 로컬 저장 키
    public static class Key
    {
        public const string PlayerData = "PlayerData";
        public const string TamaData = "TamaData";
    }

    // 밸런스 상수
    public static class Balance
    {
        public const int MaxVillageLogCount = 50;
        public const float DefaultOverweightThreshold = 0.8f;
    }
}

