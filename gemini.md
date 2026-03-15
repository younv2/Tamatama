this is unity project.

You should search just 
Assets/00.Scenes
Assets/01.Scripts
Assets/02.Resources
Assets/Resources
Docs/Design (Specific design documents)

If you want to check another folder then you need ask to me.

---

### **Core Design Documents**
- **[Character Generation System](Docs/Design/Character_Generation_System.md)**: 타마 캐릭터 생성, 랜덤 스탯/등급, 적성 및 스킬 부여 로직에 대한 모든 기획 및 설계 내용이 담겨 있습니다. **캐릭터 관련 구현 시 이 문서를 반드시 최우선으로 참조하세요.**

---

### **Important Ignored Data (GitIgnore)**
- **경로**: `Assets/02.Resources/Remote/Data/`
- **주요 파일**: `Race.json`, `Egg.json`, `Item.json`, `GlobalConfig.json`
- **데이터 동기화 (DataSync)**:
    - **위치**: `CD/DataSync/Sync Data` 메뉴 (Editor)
    - **로직**: `DataSyncerEditor.cs`가 구글 시트 데이터를 가져와 로컬 JSON으로 변환합니다.
    - **주의**: JSON을 직접 수정해도 다시 Sync하면 덮어씌워질 수 있으니, 중요한 데이터 구조 변경 시 구글 시트 컬럼명과 연동을 확인하세요.
- **접근 방법**:
    1. 검색 툴 사용 시 `no_ignore: true` 파라미터를 반드시 포함하세요.
    2. 구글 시트 분석이 필요하면 URL(공개된 경우)을 요청하세요. `web_fetch`를 통해 직접 읽을 수 있습니다.
    - **URL**: [Tamatama Data Sheet](https://docs.google.com/spreadsheets/d/1qoDld5j-F5qvgTxgeP1vj_Y9k6jr7uUFKo9dQnPN3u4/edit?gid=0#gid=0)

---

### **Project Architecture & Core Information**

#### **1. Structure & Namespaces**
- **CD.Core (`Assets/01.Scripts/CDCore`)**: Foundational systems. **Uses `namespace CD.Core`.**
- **CD.Middle (`Assets/01.Scripts/CDMiddle`)**: Data, Network, and high-level manager classes. **No namespace used.**
- **CD.Business (`Assets/01.Scripts/CDBuisness`)**: Game-specific logic and UI implementation. **No namespace used.**

#### **2. UI System (`Assets/01.Scripts/CDCore/UI`)**
- **UIManager**: A singleton that manages all UI elements.
- **UI Categories**:
  - `BasePopup`: Stack-based UI (popups). Managed in a list, supports escape closing.
  - `BaseUI`: Fixed UI (HUD, panels). Not stack-based.
- **UI Prefabs**: Located in `Assets/02.Resources/BuiltIn/Prefabs/UI/`. Categorized into `Popup`, `Element`, and `Tooltip`.
- **Canvas Management**: Uses `CanvasType` (HUD, Popup, Fade, etc.) to manage different layers and containers.

#### **3. Resource Management (`Assets/01.Scripts/CDCore/Resource`)**
- **ResourcesSystem**: Singleton managing Addressable assets.
- **Technologies**: Heavily uses **Addressables** and **UniTask** for asynchronous loading.

#### **4. Data Management (`Assets/01.Scripts/CDMiddle/Data`)**
- **DataManager**: Singleton handling `GameData` and `PlayerData`.
- **Initialization**: `DataManager.InitAsync()` is called at startup.

#### **5. Technical Stack & Conventions**
- **Async Workflow**: Uses `UniTask` (`Cysharp.Threading.Tasks`) for all async operations.
- **Design Patterns**: 
  - `Singleton<T>` and `MonoSingleton<T>`.
  - `EventBus` for decoupled communication.
  - `StateMachine` for complex state logic.
- **Logging**: `CDLogger` is the custom logging utility.
- **Initialization Entry Point**: `GameEntry.cs` (typically in the entry scene) initializes all core managers.

#### **6. Key Directories for Search**
- `Assets/01.Scripts/CDCore`: Framework systems.
- `Assets/01.Scripts/CDMiddle`: Data/Network logic.
- `Assets/01.Scripts/CDBuisness`: Game features.
- `Assets/02.Resources/BuiltIn/Prefabs/UI`: UI Prefabs.
- `Assets/02.Resources/Remote/Data`: Remote data assets.

---

### **User's Coding Style & Habits**

#### **1. Naming Conventions**
- **Fields**: Private member fields use the `m_` prefix (e.g., `m_Popups`, `m_Handles`).
- **Parameters**: Method parameters use the `_` prefix (e.g., `string _path`, `T _popup`).
- **Methods**: PascalCase for all methods. Async methods must have the `Async` suffix (e.g., `InitAsync`).

#### **2. Async & Logic Patterns**
- **UniTask**: Prefer `UniTask` over Coroutines or standard Tasks for all asynchronous operations.
- **Initialization**: Use `IInitializable` interface and `async UniTask InitAsync()` for system setup.
- **Logging**: Always use `CDLogger` instead of `Debug.Log`.
- **Singletons**: Use `Singleton<T>` or `MonoSingleton<T>` for manager classes.

#### **3. Documentation & Organization**
- **File Headers**: Include a summary block at the top of scripts in **Core** and **Middle** logic ONLY. **Do not add headers to Business logic.**
  ```csharp
  /*
      ClassName v1.0
      기능: Description
      Todo: Pending tasks
  */
  ```
- **Architectural Layers**: Maintain strict separation between `Core` (engine/util), `Middle` (data/network), and `Business` (game logic).
- **Error Handling**: Use `try-catch` blocks in resource loading and critical logic, ensuring failures are logged via `CDLogger.LogError`.

---

### **AI Agent Rules (Mandatory)**

#### **1. 코어 시스템 수정 금지 (No Unauthorized Core Modification)**
- `CDCore` 및 `CDMiddle` 내의 핵심 매니저 클래스나 베이스 클래스(예: `UIManager`, `BasePopup` 등)를 수정할 때는 **반드시 사전에 사용자에게 변경 의도와 이유를 설명하고 허락을 받아야 합니다.**
- 사용자 요청이 해당 클래스의 자식 클래스나 비즈니스 로직(`CDBuisness`)에 국한된 경우, 코어 로직을 임의로 변경하여 해결하려 하지 마세요.

#### **2. 질문 우선 원칙 (Ask Before Acting)**
- 요청 사항이 기존 시스템 설계와 충돌하거나, 더 나은 대안이 보일 경우 **독단적으로 수정하지 말고 먼저 질문하세요.**
- "이런 문제가 있는데, 코어를 수정할까요? 아니면 다른 우회 방법을 제안할까요?"와 같이 선택지를 제공하여 사용자의 의도를 확인하세요.

#### **3. 버전 관리 준수 (Version Consistency)**
- 파일 헤더의 버전 정보를 사용자 동의 없이 올리지 마세요. (예: 0.1에서 1.0으로 임의 점프 금지)

---
