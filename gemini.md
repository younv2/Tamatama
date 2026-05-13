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
Refer to `Docs/Design/Project_Summary_20260513.md` for the latest session outcomes and `Docs/Design/Core_Design_Summary.md` for foundational gameplay loops.

---

## 3. Directory Access
Search/read only: `Assets/00.Scenes`, `Assets/01.Scripts`, `Assets/02.Resources`, `Assets/Resources`, `Docs/Design`.
Note: Core logic is in `Assets/01.Scripts/CDBusiness` (Fixed typo from CDBuisness).

---

## 4. Work Progress (Summary)
- **Economic & Interaction Loop**: 'Market Maker' model. Implemented **Tiered Service (Menu)** system for buildings where Tamas choose services based on Level and Integrity. High Stress + Low Integrity can trigger embezzlement behavior.
- **Quest & Unlock**: Narrative-driven loop implemented with async sequence control. Added **Data Integrity Auto-Fix** for quest predecessors and **Multi-Content Unlock Popup** with sequential animation.
- **Dungeon System**: Real-time simulation with weighted room generation. Enhanced party selection UI with visual feedback and stable sorting.
- **Core Optimization**: **Lazy Initialization** in `TextUI` for reliable rendering, UI Sibling Index management for pooled objects, and enhanced **Data Sync** tool supporting nested objects (`|`) and strict string parsing for coordinates (`2,2`).
- **Polishing**: GNB navigation optimization (closes all popups), intelligent Village History logs, and standardized UI lifecycle.

---

## 4. Key Data & Sync
- **Path**: `Assets/02.Resources/Remote/Data/`
- **Delimiters**: `&:&` (Key-Value), `&&` (Item separator).
- **Sync**: Use `CD/DataSync/Sync Data` in Editor.

---

## 5. Technical Stack
- **Layers**: `CDCore` (Framework), `CDMiddle` (Data/Enums), `CDBusiness` (Features).
- **Systems**: Behavior Tree AI, UIManager (Singleton), ResourcesSystem (Addressables + UniTask).
