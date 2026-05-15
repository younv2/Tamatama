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
- **UI Guide & Navigation**: Implemented `UIGuideManager` (Singleton) for smart, path-based visual guidance (`GuidePath` via List<string>). Supports right-to-left evaluation for nested popups, dynamic target snapping (using `rect.center`), and case-insensitive matching for duplicate keys (e.g., `CloseBtn`). 
- **Popup & Animation**: Overhauled `NewContentUnlockPopup` for zero-latency sequential display (0.15s root, 0.1s slot intervals). Improved GNB logic to selectively close popups while protecting initial story dialogues.
- **Quest & Dialogue**: Narrative-driven loop with async sequence control. Added data integrity auto-fix for predecessors. Dialogue speed increased (minimum 0.2s) with auto-hiding guide finger during sequences.
- **Core Optimization**: Lazy initialization in `TextUI`, Sibling Index management for pooled objects, and enhanced Data Sync tool supporting nested objects/arrays.
- **System Stability**: Added `IsQuitting` to `MonoSingleton` and patched `CDButton.OnDisable` to silence "Ghost Singleton" logs during app shutdown.

---

## 5. Technical Stack
- **Layers**: `CDCore` (Framework), `CDMiddle` (Data/Enums), `CDBusiness` (Features).
- **Systems**: Behavior Tree AI, UIManager (Singleton), ResourcesSystem (Addressables + UniTask).
