# Tamatama Project Context

## 1. Directory Access Rules
Search and read only within these folders:
- `Assets/00.Scenes`
- `Assets/01.Scripts`
- `Assets/02.Resources`
- `Assets/Resources`
- `Docs/Design` (Specific design documents)
*Ask user before checking other folders.*

---

## 2. Important Data & Sync
- **Remote Data Path**: `Assets/02.Resources/Remote/Data/`
- **Key Files**: `Race.json`, `Egg.json`, `Item.json`, `GlobalConfig.json`, `StatGrade.json`, `Personality.json`, `Skill.json`
- **Data Sync**: Google Sheets -> Local JSON via `CD/DataSync/Sync Data` (Editor).
- **URL**: [Tamatama Data Sheet](https://docs.google.com/spreadsheets/d/1qoDld5j-F5qvgTxgeP1vj_Y9k6jr7uUFKo9dQnPN3u4/edit?gid=0#gid=0)
- **Note**: Use `no_ignore: true` for remote data. Do not manually edit JSON if sync is active.

---

## 3. Core Design Documents
- **[Character Generation System](Docs/Design/Character_Generation_System.md)**: Core logic for hatching, stats, and personalities. **Refer to this first for any character-related tasks.**

---

## 4. Architecture & Technical Stack
- **Layers**: 
  - `CDCore` (`CD.Core`): Framework, UI base, Resource, Sound.
  - `CDMiddle`: Data/Network logic (No namespace).
  - `CDBusiness`: Game features, specific UI (No namespace).
- **UI System (Hybrid Architecture)**: 
  - **uGUI**: Namespace `CD.Core.UGUI`. Used for World-space UI (Name tags, etc.).
  - **UI Toolkit**: Namespace `CD.Core.UIToolkit`. **Main system for all game popups and GNB.**
  - **Base Classes**: `BasePopup_UIT`, `BaseUI_UIT` (Core UIT logic).
  - **Managers**: 
    - `UIManager_UIT`: Supports async loading (`ResourcesSystem`), layer-based container management (`CanvasType`), and popup stack management.
  - **Text System**: Integrated TMP (Font Definition) via USS styling.

- **Resource**: `ResourcesSystem` (Addressables + UniTask).

- **Data**: `DataManager` (GameData, PlayerData). `SaveManager` (JSON persistence).
- **Patterns**: `Singleton<T>`, `EventBus`, `StateMachine`, `UniTask`.
- **Naming**: Fields `m_Field`, Params `_Param`, Methods `PascalCase`.

---

## 5. Work Progress (2026-03-15 Updates)

### UI & GNB (UI Toolkit Migration)
- **Mass Migration to UI Toolkit**:
  - Re-implemented GNB as `GlobalNavigationBar_UIT` (Fixed UI).
  - Implemented all core popups: `Building`, `Tama`, `Inventory`, `Shop`, `HatchStation`, `SetNickname`, `ItemDetail`, `TamaDetail`.
- **Advanced UIManager_UIT**:
  - **Layer System**: Automatic container generation based on `CanvasType` (HUD, GNB, Popup, System).
  - **Stack Management**: `CloseTopPopup` support for Escape key handling.
  - **Async Loading**: Seamless integration with `ResourcesSystem` for UIT prefabs.
- **Styling & Layout**:
  - Centralized USS styling (`BuildingPopup.uss`, etc.).
  - Grid-based layouts using `flex-wrap` for inventory and lists.
  - TMP Font Definition applied via Global USS rules.

### Character Generation (Hatching)
- Implemented `HatchSystem.ClaimHatchResult`:
  - **Time-based Grade**: `HatchTime * GradeFactor` (SSS ~ F).
  - **Individual Stat Rolling**: STR, AGI, INT, LUK, STA, END rolled independently.
- **Refined Personality System (T-Code)**:
  - 4 Axes: Boldness (B/C), Efficiency (S/T), Sociability (L/I), Mindset (O/P).
  - 16 Personality types with Korean localized names via `PersonalityExtensions`.
  - Data-driven initial ranges from `Personality.json`.

### Map & Building System (New)
- **Grid-based Placement**:
  - Centralized `GridManager` (Singleton) for occupancy and coordinate conversion.
  - `PlacementManager` (Singleton) for building ghost previews and placement logic.
  - No rotation support for stability.
- **Centralized Input**:
  - `TouchManager` (MonoSingleton) manages all mouse/touch inputs.
  - `GameInputMode` (Normal, Placement) prevents input overlap with UI.
- **Tama Navigation**:
  - Grid-aware wandering logic: Tamas detect non-walkable cells and obstacles.
  - Real-time Y-sorting for natural visual layering.

### UI Architecture Improvements
- **GNB Refactoring**: Dictionary-based mapping for `GNBType` to `BasePopup` Types.
- **UIManager Enhancement**: Added non-generic `ShowPopup(Type)` and `ClosePopup(Type)` for cleaner management of dynamic UI.

### Data & Item Management Rules (Refined)
- **ID Convention (Unique Slug)**:
  - ID serves only as a unique identifier (e.g., `human_egg_01`, `gold_coin`, `bench_wood_01`).
  - No logic should depend on the internal structure of the ID string.
- **Explicit Attribute Fields**:
  - All attributes (Type, Grade, TargetId) are explicitly defined in `ItemSettingData`.
  - Use `ItemMetaDataUtil` to access these attributes (Data-Driven approach).
- **Extensibility**:
  - Use `TargetId` to link items with other systems (e.g., Building ID, Skill ID).
- **Currency & Quantity Management**:
  - Use `long` type for item counts (`Count`) and maximum stacks (`MaxStack`) to ensure precision and support high currency values.
- **Save & Tools**:
  - Added `BuildingSettingData` for data-driven building attributes (Size, Costs, InteractionType).
  - Supported multi-currency costs via array fields in JSON (`CostTypes`, `Costs`).


---

## 6. AI Agent Mandates
1. **Core Modification**: Explain and ask permission before modifying `CDCore` or `CDMiddle`.
2. **Coding Style**: Follow `m_` prefix for private fields and `_` for parameters. Use `CDLogger`.
3. **Version Consistency**: Do not jump versions in file headers without permission.
4. **Validation**: Always verify changes by running/checking relevant systems.
