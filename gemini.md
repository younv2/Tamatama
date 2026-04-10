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
- **Key Files**: `Race.json`, `Egg.json`, `Item.json`, `GlobalConfig.json`, `StatGrade.json`, `Personality.json`, `Skill.json`, `VisualParts.json`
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

## 5. Work Progress (2026-04-10 Updates)

### Character Generation & Visual System (Refactored)
- **Data-Driven Visual DNA**:
  - Removed `BaseBodyId` from `Race.json`.
  - **Body Randomization**: `Body` is now integrated into the `VisualDNA` system.
  - **Visual Pool System**: Added `VisualPool` to `Egg.json` and `VisualParts.json` to allow specific eggs (e.g., Premium, Event) to have unique visual pools.
  - **Hatch Logic**: `HatchSystem` now filters visual parts by Race, Grade, and the Egg's `VisualPool`.
- **Bug Fixes**:
  - Fixed `KeyNotFoundException` by using `Item.TargetId` to correctly reference `Egg.json` data.
  - Fixed data class naming inconsistencies (`GradeDataDic`).

### Tama Navigation & Animation (SPUM)
- **State-Driven AI & Animation**:
  - `TamaObject` uses explicit states (`Wandering`, `MovingToGate`, `InDungeon`).
  - **SPUM Animation Sync**: Integrated `SPUM_Prefabs` to control `IDLE` and `MOVE` animations.
  - **Dynamic Flipping**: Characters automatically flip `localScale.x` based on movement direction.
- **Pathfinding (A-Star)**: 
  - Robust A* implementation with diagonal move validation.
  - Smooth waypoint-to-waypoint movement with per-frame collision validation.

### Dungeon & Party System
- **Exploration Energy System**: 
  - Limits rooms per run. Max Energy: `(Avg VIT * 2) + (Avg END * 1)`.
- **6-Stat Role Definitions**:
  - **STR**: [Combat] Phys ATK / [Collection] Weight & Inventory.
  - **AGI**: [Combat] Speed & Evasion / [Collection] Trap Evasion & Faster exploration.
  - **INT**: [Combat] Magic ATK & MP / [Collection] Hidden Room & Item count.
  - **LUK**: [Combat] Critical / [Collection] Rare Item & Curse evasion.
  - **VIT (Vitality)**: Common Max HP.
  - **END (Endurance)**: Common DEF & Environmental Resistance.
- **Dungeon Simulator 2.0**: Calculates results (Combat, Treasure, Traps) based on party stats.

### UI & UX Improvements
- **Tama Detail UI**: 3-Tab structure ([Status], [Detail], [Equip]) optimized for mobile portrait.
  - **[Status]**: Hexagonal Radar Chart for 6 stats and Personality (T-Code) bars.
- **Technical Sync**: All UI labels and calculations updated to use **`VIT` (Vitality)** instead of `STA`.

---

## 6. AI Agent Mandates
1. **특수 명령 ("정리해줘!")**: 사용자가 "정리해줘!"라고 요청하면, 현재까지의 작업 진행 상황을 `gemini.md`의 `Work Progress` 섹션과 관련 기획 문서(`Docs/Design/*.md`)에 즉시 동기화하고 정리해야 함.
2. **Core Modification**: Explain and ask permission before modifying `CDCore` or `CDMiddle`.
3. **Coding Style**: Follow `m_` prefix for private fields and `_` for parameters. Use `CDLogger`.
4. **Version Consistency**: Do not jump versions in file headers without permission.
5. **Validation**: Always verify changes by running/checking relevant systems.
