# Tamatama Project Context

## 1. Mandates
- **Directives Only**: Do NOT perform tasks unless explicitly instructed ("Fix X", "Implement Y"). Concepts and "think about X" are inquiries; provide text analysis only.
- **Data Integrity**: **Google Sheets is the Source of Truth.** All remote JSONs are sync-controlled. Never edit local JSONs.
- **Sheet Reference**: When the user says "**시트 확인해줘!**", use this URL: [Tamatama Data Sheet](https://docs.google.com/spreadsheets/d/1qoDld5j-F5qvgTxgeP1vj_Y9k6jr7uUFKo9dQnPN3u4/edit?gid=0#gid=0).
- **Data Access**: All data fields (PlayerData, TamaData, etc.) MUST be **public**. No encapsulation unless requested.
- **Naming**: 
  - Fields: `m_Field` (m_ + PascalCase)
  - Params: `_param` (_ + camelCase)
  - Locals: `localVariable` (camelCase, NO underscore)
  - Methods: `PascalCase`
- **Logging**: Use `CDLogger.Log("msg", CDLogType.Type)`. NEVER use `Debug.Log`.
- **Constants**: Use `GlobalData` for strings/constants. Use `GameEnums` for enums. No magic strings in business logic.

---

## 2. Documentation Policy
- **Local Files (`gemini.md`, `Docs/Design/*.md`)**: Written in **English**. Optimized for AI context efficiency and token saving. Focus on technical architecture, system state, and logic.
- **External Archive (Notion)**: Written in **Korean**. Optimized for human readability. Focus on daily progress, feature descriptions, and visual updates.

---

## 3. Strategic Vision
Refer to Notion [Project Summaries](https://www.notion.so/Project-Summaries-36138f1b01c281dab7eef102efe4894a) for detailed history.

---

## 4. Work Progress (AI-Readable Summary)
- **UI Guide & Navigation**: Implemented `UIGuideManager` (Singleton). Supports `GuidePath` (JSON Array via `List<string>`) with right-to-left evaluation for nested UI hierarchy. Features **Parent-Link Tracking**: pointer finger parents to the target UI for zero-Update cost tracking (supports Sliders/ScrollViews). Includes case-insensitive matching and multi-registry for duplicate keys (prioritizes active buttons). Auto-hides during dialogues.
- **Popup & Animation Overhaul**: Achieved zero-latency entrance for `NewContentUnlockPopup` (0.15s root, 0.1s slot intervals). Removed blocking icon loading waits; icons now appear dynamically upon load. GNB logic refined to selectively close popups (Tab -> None) while protecting system/story overlays during initialization.
- **System Stability & Safety**: Integrated `IsQuitting` state in `MonoSingleton` to prevent shutdown log spam. Patched `CDButton.OnDisable` and `BaseSlot.OnDisable` for safe unregistration. Unified `BaseSlot` and `CDButton` under a common `RegisterTarget` interface for guide compatibility.
- **Core Optimization**: Enforced `GetComponentInChildren` for slot button discovery. Optimized dialogue typing speed (min 0.2s). Standardized `Data Sync` for `List<string>` array support.

---

## 5. Technical Stack
- **Layers**: `CDCore` (Framework), `CDMiddle` (Data/Enums), `CDBusiness` (Features).
- **Systems**: Behavior Tree AI, UIManager (Singleton), ResourcesSystem (Addressables + UniTask).
