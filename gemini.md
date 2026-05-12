# Tamatama Project Context

## 1. Mandates
- **Directives Only**: Do NOT perform tasks unless explicitly instructed ("Fix X", "Implement Y"). Concepts and "think about X" are inquiries; provide text analysis only.
- **Data Integrity**: **Google Sheets is the Source of Truth.** All remote JSONs are sync-controlled. Never edit local JSONs.
- **Data Access**: All data fields (PlayerData, TamaData, etc.) MUST be **public**. No encapsulation unless requested.
- **Naming**: 
  - Fields: `m_Field` (m_ + PascalCase)
  - Params: `_param` (_ + camelCase)
  - Locals: `localVariable` (camelCase, NO underscore)
  - Methods: `PascalCase`
- **Logging**: Use `CDLogger.Log("msg", CDLogType.Type)`. NEVER use `Debug.Log`.
- **Constants**: Use `GlobalData` for strings/constants. Use `GameEnums` for enums. No magic strings in business logic.

---

## 2. Strategic Vision
Refer to `Docs/Design/Core_Design_Summary.md` for the single source of truth regarding project vision, gameplay loops, and economic systems.

---

## 3. Directory Access
Search/read only: `Assets/00.Scenes`, `Assets/01.Scripts`, `Assets/02.Resources`, `Assets/Resources`, `Docs/Design`.
Note: Core logic is in `Assets/01.Scripts/CDBusiness` (Fixed typo from CDBuisness).

---

## 4. Work Progress (Summary)
- **Quest & Unlock**: Narrative-driven loop [Build -> Hatch -> Dungeon -> Market] implemented with async sequence control and UI shortcuts.
- **Economic Loop**: 'Market Maker' model. Lord buys loot from Tamas (with dynamic pricing) and sells back necessities. Debt system abolished.
- **Dungeon System**: Real-time simulation with weighted room generation, gathering nodes, and visual result briefings.
- **Polishing**: Intelligent Village History logs, localized AI bubbles ("No Money!"), and standardized UI lifecycle.

---

## 4. Key Data & Sync
- **Path**: `Assets/02.Resources/Remote/Data/`
- **Delimiters**: `&:&` (Key-Value), `&&` (Item separator).
- **Sync**: Use `CD/DataSync/Sync Data` in Editor.

---

## 5. Technical Stack
- **Layers**: `CDCore` (Framework), `CDMiddle` (Data/Enums), `CDBusiness` (Features).
- **Systems**: Behavior Tree AI, UIManager (Singleton), ResourcesSystem (Addressables + UniTask).
