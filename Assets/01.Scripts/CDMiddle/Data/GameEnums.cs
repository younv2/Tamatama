using System;
using UnityEngine;

#region Equipment Enums
public enum EquipmentType
{
    None = 0,
    Head,
    BodyArmor,
    Weapon,
    Accessory
}
#endregion

#region Tama Enums
[Serializable]
public enum AptitudeType
{
    Gathering,
    Combat,
    Crafting
}

[Serializable]
public enum SkillType
{
    None = 0,
    Passive,
    Active
}

[Serializable]
public enum StatType
{
    None = 0,
    // 주스탯 (Base)
    STR, AGI, INT, LUK, VIT, END,
    // 상세/파생 스탯 (Derived)
    ATK_Phys, ATK_Mag,
    DEF_Phys, DEF_Mag,
    Crit_Rate, Crit_Dmg,
    MoveSpeed, ActionSpeed,
    WeightCapacity, SearchRange,
    Crafting,

    // 소모성 상태 스탯 (Consumable)
    HP, Energy, Stress
}

[Serializable]
public enum StatGrade
{
    F = 0, E, D, C, B, A, S, SS, SSS, MaxGrade
}

[Serializable]
public enum RaceType
{
    None = 0, Human, Devil, Golem, ALL = 99
}

[Serializable]
public enum VisualPartType
{
    None = 0,
    Body,       // 피부 (기본 몸체)
    Eyes,       // 눈
    Hair,       // 머리카락
    FaceHair,   // 수염
    Helmet,     // 투구/모자
    Cloth,      // 의상 (몸통 + 팔 세트)
    Armor,      // 갑옷 (몸통 + 팔 세트)
    Pants,      // 바지 (다리 좌/우 세트)
    Back,       // 망토/날개
    Weapon      // 무기
}

public enum PersonalityType
{
    BSLO, BSLP, BSIO, BSIP, BTLO, BTLP, BTIO, BTIP,
    CSLO, CSLP, CSIO, CSIP, CTLO, CTLP, CTIO, CTIP
}

public static class PersonalityExtensions
{
    public static string GetLocalizedName(this PersonalityType type)
    {
        return CD.Core.LocalizingManager.Instance.GetText(LocalizationCategory.PersonalityType, type.ToString());
    }
}

public static class StatGradeExtensions
{
    public static Color GetColor(this StatGrade grade)
    {
        return grade switch
        {
            StatGrade.F => new Color(0.7f, 0.7f, 0.7f), // Gray
            StatGrade.E => new Color(0.9f, 0.9f, 0.9f), // Light Gray
            StatGrade.D => Color.white,
            StatGrade.C => new Color(0.4f, 0.8f, 0.4f), // Green
            StatGrade.B => new Color(0.3f, 0.6f, 1.0f), // Blue
            StatGrade.A => new Color(0.7f, 0.4f, 1.0f), // Purple
            StatGrade.S => new Color(1.0f, 0.7f, 0.2f), // Orange
            StatGrade.SS => new Color(1.0f, 0.3f, 0.3f), // Red
            StatGrade.SSS => new Color(1.0f, 0.9f, 0.0f), // Gold
            _ => Color.white
        };
    }
}

public enum TamaState 
{ 
    Wandering, 
    MovingToGate, 
    InDungeon, 
    Waiting, 
    Interacting, 
    PickedUp 
}

public enum PortraitViewType
{
    Face,   // 얼굴 크롭
    Full,   // 전신
}

public enum JobType
{
    None = 0,
    Novice,
    Adventurer,
    Porter,
    Scout,
    Police,
    Blacksmith,
    Chef,
    Alchemist,
    Merchant,
    Doctor,
    Farmer,
    Architect,
    Scholar,
    Bard,
    Priest
}

public enum QuestType
{
    None = 0,
    Build,          // 특정 건물 건설
    Hatch,          // 타마 부화
    CollectItem,    // 특정 아이템 수집
    Population,     // 특정 인구수 도달
    DungeonClear,   // 던전 클리어
}
#endregion

#region Item & Economy Enums
public enum ItemType
{
    None,
    Currency,
    Rune,       // 장비 대신 룬 사용
    Goods,
    Egg,
    Build
}

public enum RuneShape
{
    None = 0,
    Triangle, // 1번 슬롯
    Square,   // 2번 슬롯
    Pentagon, // 3번 슬롯
    Hexagon   // 4번 슬롯
}

public enum RuneSetType
{
    None = 0,
    Attack,     // 맹공 (공격력)
    Life,       // 활력 (체력)
    Speed,      // 신속 (이속/공속)
    Focus,      // 집중 (치명타)
    Craft,      // 연마 (제작 숙련도)
    Gathering,  // 채집 (채집 효율)
}

public enum ItemGrade
{
    F = 0, E, D, C, B, A, S, SS, SSS
}
#endregion

#region Building Enums
public enum BuildingType
{
    None,
    Building,
    Decoration
}

public enum BuildingInteractionType
{
    None,
    Rest,   // 여관 (HP)
    Work,
    Play,   // 오락 (Stress)
    Eat,     // 식당 (Energy)
    Market  // 시장 (아이템 매매)
}
#endregion

#region System & UI Enums
public enum GameInputMode
{
    None,
    Normal,
    Placement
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
    DevConsole = 9999
}

public enum SoundType 
{ 
    Master,
    BGM,
    FX
}

public enum TooltipType
{
    Base,
}

public enum ExportFormat { JSON, CSV }
public enum LocalizationLanguage { KO, EN }
public enum FontPolicy { Auto, Fixed }
public enum LogLevel { Info, Warning, Error }
public enum CDLogType
{
    System,
    Gameplay,
    UI,
    Network,
    Audio,
    Performance,
    Custom
}
#endregion

#region AI Enums
public enum BTStatus
{
    Failure,
    Success,
    Running
}
public enum LocalizationCategory
{
    Common,
    QuestTitle,
    QuestDesc,
    BuildingName,
    DungeonName,
    DungeonDesc,
    ItemName,
    ItemDesc,
    TamaBubble,
    ToastMessage,
    VillageHistory,
    Unlock,
    DungeonResult,
    PersonalityType,
    DialogueSpeaker,
    DialogueContent,
    JobName,
    RaceName,
    HatchDetailPopup
}
#endregion

#region Network Enums
public enum NetResultCode
{
    Succeed = 0,
    Error_UserNotExist = 101,
    Error_SessionExpired = 102,
    Error_InvalidParameters = 103,
    Error_HackSuspicious = 104,
    Error_InvalidUserData = 105,
    Error_DBError = 106,
    Error_ServerError = 107,
    Error_SettingError = 108,
    ERROR_Unknown = 999
}

public enum HttpMethod
{
    GET,
    POST,
    PUT,
    DELETE
}

public enum ResultCode : byte
{
    Success,
    Fail
}

public enum ChatProtocol : byte
{
    SetNickname,
    Message
}

public enum PacketResult
{
    Success,       // 패킷 하나를 성공적으로 처리함 (다음 패킷을 또 읽어봐야 함)
    Pending,       // 데이터가 아직 다 오지 않음 (기다려야 함, 루프 탈출)
    Error          // 연결이 끊겼거나 패킷이 손상됨 (클라이언트 제거 대상)
}
#endregion

#region Dungeon Enums
public enum DungeonRoomType
{
    Start,      // 시작점
    Combat,     // 일반 전투
    UnknownEvent, // [신규] 미지의 이벤트 (럭키/언럭키 미정)
    Gathering,  // [신규] 채집 노드 (광석, 식물 등)
    Boss        // 최종 보스
}
#endregion
