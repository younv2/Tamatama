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
- **UI System**: `UIManager` (Singleton). 
  - `BasePopup`: Stack-based (Popups).
  - `BaseUI`: Fixed (HUD, Panels).
- **Resource**: `ResourcesSystem` (Addressables + UniTask).
- **Data**: `DataManager` (GameData, PlayerData). `SaveManager` (JSON persistence).
- **Patterns**: `Singleton<T>`, `EventBus`, `StateMachine`, `UniTask`.
- **Naming**: Fields `m_Field`, Params `_Param`, Methods `PascalCase`.

---

## 5. Work Progress (2026-03-15 Updates)

### UI & GNB
- Fixed GNB tab switching and popup closing synchronization.
- GNB now resets selection when popups are closed via internal buttons (using `UIManager.OnPopupClosed`).
- Added "Auto Assign Base Properties" button to `BasePopupEditor`.

### Character Generation (Hatching)
- Implemented `HatchSystem.ClaimHatchResult`:
  - **Time-based Grade**: `HatchTime * GradeFactor` (SSS ~ F).
  - **Individual Stat Rolling**: STR, AGI, INT, LUK, STA, END rolled independently.
- **Refined Personality System (T-Code)**:
  - 4 Axes: Boldness (B/C), Efficiency (S/T), Sociability (L/I), Mindset (O/P).
  - 16 Personality types with Korean localized names via `PersonalityExtensions`.
  - Data-driven initial ranges from `Personality.json`.

### Data & Item Management Rules (Refined 2026-03-31)
- **Centralized Game Data**: All static game data (JSON) must be loaded and managed through `DataManager.Instance.GameData`. Specific managers (e.g., `DungeonManager`) should reference `GameData` instead of loading files directly.
- **Naming Convention**: 
  - Use `DataElement` suffix for individual items within a data list (e.g., `DungeonSettingDataElement`).
  - The container class should use the base name (e.g., `DungeonSettingData`).
- **Stat System**: `STA` (Stamina) has been renamed to **`VIT` (Vitality)** across the system to better reflect its role in Max HP and survival.
- **ID Convention (Unique Slug)**:
  - ID serves only as a unique identifier (e.g., `human_egg_01`, `gold_coin`, `bench_wood_01`).
  - No logic should depend on the internal structure of the ID string.

### Map & Tilemap System (Updated 2026-03-31)
- **Multi-Layer Tilemap Support**: `GridManager` now supports `Ground` and `Obstacles` layers.
  - **Walkability Rules**: A cell is walkable only if it has a `Ground` tile AND no `Obstacles` tile (or `GridEntity` blocking it).
- **Sorting Logic**: All environment objects and Tamas now use Y-axis based `sortingOrder` for natural visual depth.
- **Improved Wandering**: Tamas now accurately avoid terrain obstacles and cliffs using the updated `GridManager.IsWalkable`.

### Camera & Touch System (New)
- **Advanced TouchManager**: Centralized input handling for both PC and Mobile.
- **Camera Pan (Drag)**: Drag to pan the camera with screen-to-world coordinate mapping for a "sticky" feel.
- **Camera Zoom**: 
  - Supports Mouse Wheel (PC) and Pinch-to-Zoom (Mobile).
  - Smooth zooming using `Lerp` with `MinZoom` and `MaxZoom` constraints.
- **Bounds Control**: Prevents camera from moving outside the designated map area (`MinBounds`, `MaxBounds`).

### Dungeon & Party System (Phase 1-2 Implemented)
- **Data Integration**: `DungeonSettingData` is now fully integrated into the `DataManager` boot sequence.
- **Room-Based Exploration**: Dungeons consist of `RoomCount` rooms.
  - Each room has `EventChance` for lucky/unlucky events and `BranchChance` for map splitting.
- **Exploration Energy System**: 
  - Limits the number of rooms a party can explore per run.
  - **Max Energy Formula**: `(Party Average VIT * 2) + (Party Average END * 1)`.
  - **Consumption**: `EnergyCostPerRoom` (from `Dungeon.json`) per room move. Bonus consumption for traps or difficult battles.
  - **Exhaustion**: Reaching 0 energy leads to forced retreat.
- **6-Stat Role Definitions (Combat vs Collection)**:
  - **STR (Strength)**: [Combat] Phys ATK / [Collection] Weight & Inventory Capacity.
  - **AGI (Agility)**: [Combat] Attack Speed & Evasion / [Collection] Trap Evasion & Faster exploration.
  - **INT (Intelligence)**: [Combat] Magic ATK & MP / [Collection] Hidden Room discovery & Item count.
  - **LUK (Luck)**: [Combat] Critical chance / [Collection] Rare Item discovery & Curse evasion.
  - **VIT (Vitality)**: [Common] Max HP for the whole party.
  - **END (Endurance)**: [Common] Physical/Magic DEF & Environmental Resistance.
- **Dungeon Simulator 2.0**: 
  - Uses official `TamaData` properties for real-time stat calculation.
  - Calculates exploration results (Combat, Treasure, Traps) based on party-wide stat totals.
  - **Test Command**: Press `D` in Editor to simulate a 3-Tama party expedition.

### UI Architecture Improvements
- **Dungeon UI Preparation**: `DungeonSlot` and `DungeonSettingData` added to support dynamic dungeon lists.
- **Initialization**: `DungeonManager` added to the `GameSystem` boot sequence.


---

## 6. AI Agent Mandates
1. **Core Modification**: Explain and ask permission before modifying `CDCore` or `CDMiddle`.
2. **Coding Style**: Follow `m_` prefix for private fields and `_` for parameters. Use `CDLogger`.
3. **Version Consistency**: Do not jump versions in file headers without permission.
4. **Validation**: Always verify changes by running/checking relevant systems.
