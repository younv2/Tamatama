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
- **Key Files**: `Race.json`, `Egg.json`, `Item.json`, `GlobalConfig.json`, `StatGrade.json`, `Personality.json`, `Skill.json`, `VisualParts.json`, `Building.json`, `Job.json`
- **Data Sync**: Google Sheets -> Local JSON via `CD/DataSync/Sync Data` (Editor).
- **URL**: [Tamatama Data Sheet](https://docs.google.com/spreadsheets/d/1qoDld5j-F5qvgTxgeP1vj_Y9k6jr7uUFKo9dQnPN3u4/edit?gid=0#gid=0)
- **Note**: Use `no_ignore: true` for remote data. Do not manually edit JSON if sync is active.

---

## 3. Core Design Documents
- **[Character Generation System](Docs/Design/Character_Generation_System.md)**: Core logic for hatching, stats, personalities, and job system.
- **[AI & Interaction System](Docs/Design/AI_Interaction_System.md)**: Behavior Tree logic and building interactions.

---

## 4. Architecture & Technical Stack
- **Layers**: 
  - `CDCore` (`CD.Core`): Framework, UI base, Resource, Sound, AI (BT).
  - `CDMiddle`: Data/Network logic.
  - `CDBusiness`: Game features, specific UI.
- **AI System**: Behavior Tree (BT) 기반 자율 행동 시스템.
- **UI System**: `UIManager` (Singleton). 
- **Resource**: `ResourcesSystem` (Addressables + UniTask).
- **Data**: `DataManager` (GameData, PlayerData). `SaveManager` (JSON persistence).
- **Naming**: Fields `m_Field`, Params `_Param`, Methods `PascalCase`.

---

## 5. Work Progress (2026-04-13 Updates)

### Mobile Stability & Async Optimization
- **Initialization Fix**: `GameSystem`에서 `#if UNITY_EDITOR`를 제거하여 모바일에서도 매니저 초기화 및 캔버스 생성을 보장함.
- **Async/Await Standardization**: `JsonParser`, `GameData`, `DataManager` 등에서 사용하던 동기식 `WaitForCompletion`을 `UniTask` 비동기 호출로 전면 교체하여 모바일 메인 루프 충돌 해결.
- **Manager Integrity**: `UIManager`, `ResourcesSystem` 등에 `IsInit` 상태 체크 로직을 강화하여 비동기 초기화 도중 발생하는 레이스 컨디션을 방지함.

### Personality & Job System (Refactored)
- **4-Axis Personality**: 성격 시스템을 `Boldness`, `Efficiency`, `Sociability`, `Mindset`(규율성)의 4개 고정 축으로 재편.
- **Mindset-Driven Behavior**: 모든 직업이 `Mindset` 수치에 따라 '질서'(정석 수행) 혹은 '편법'(지름길/횡령/사고) 방식으로 작동하도록 행동 로직 설계.
- **Expanded Specialized Jobs**: 총 14종의 전문 직업군(Adventurer, Porter, Police, Blacksmith, Chef, Scholar, Bard, Merchant, Doctor, Farmer, Architect, Alchemist, Priest, Scout) 정의 및 데이터 연동 완료.
- **Dungeon Entry Rules**: 던전 파티를 [모험가, 짐꾼]으로 제한하여 직업 간의 역할 분담과 전략적 파티 구성 유도.

### Data Sync & Architecture Optimization
- **Advanced Data Syncer**: 구글 시트 내에서 `&:&`(키-값)와 `&&`(항목 구분) 구분자를 사용하여 복잡한 딕셔너리/리스트 구조를 시트 한 칸에서 자동으로 파싱하는 기능 구현.
- **Generic Data Pipeline**: `GameData.cs`에 제네릭 기반 공통 로드 메서드(`LoadDataAsync`, `LoadGroupedDataAsync`)를 도입하여 초기화 코드를 최적화하고 병렬 로딩 처리.
- **Data Model Alignment**: 개편된 시트 구조에 맞춰 `Race`, `Building`, `Job` 등 주요 데이터 클래스의 필드를 딕셔너리 기반으로 대대적 수정.
- **GameSystemEditor Enhancement**: 인스펙터 상에서 즉시 데이터 동기화를 실행하거나 동기화 설정 파일을 확인할 수 있는 단축 버튼 추가.

### Economy & Transaction System (Refactored)
- **Market Brokerage System**: 유저(영주)가 '마켓 메이커'가 되는 중개 모델 구축. 타마는 시장에 물건을 즉시 매입가(기본가 90%)로 팔고, 유저는 이를 보관했다가 타마에게 매출가(기본가 100%)로 판매하여 시세 차익(수수료) 획득.
- **Emergency Loan & Auto-Repayment**: 타마가 파산하여 일을 못 하거나 시설 이용이 불가능할 때 마을 금고에서 자동으로 빌려주는 '긴급 대출' 시스템 구현. 수입 발생 시 수입의 50%를 자동으로 빚 상환에 사용하는 자동 상환 로직 연동.
- **System Liquidity Backup**: 유저(마을 금고)의 자금이 0일 때도 경제가 멈추지 않도록 시스템에서 긴급 자금을 발행하여 타마의 물건을 매입해주거나 대출해주는 '경제 데드락 방지' 장치 마련.

### AI & Visual Feedback
- **Integrated Portrait Studio (Integrated)**: `PortraitManager`를 삭제하고 `TamaManager` 내부로 기능을 통합. 맵 밖(-1000, -1000) 독립 스튜디오에서 캐릭터 얼굴(0.25) 및 전신(0.7) 크롭 촬영 지원.
- **Sequential Capture System**: `SemaphoreSlim` 기반의 순차 촬영 로직을 도입하여 여러 UI 슬롯이 동시에 서로 다른 타마 이미지를 정확하게 캡처하도록 보장.
- **Self-Cleaning AI (Inventory)**: 타마가 가방 무게의 80% 이상을 채우거나 빚이 있을 때 자동으로 마을 '시장(Market)'을 찾아가 전리품을 정리하는 자율 판단 로직 추가.
- **Automated Interaction Payment**: 시설 이용 시 비용을 체크하고, 부족 시 자동으로 대출을 신청하여 끊김 없는 상호작용 수행.
- **Optimized Floating Text (World Space)**: `TextWorld` (TMP)를 활용한 고성능 월드 공간 플로팅 텍스트 시스템 구축. 

### Editor & System Stability
- **GUIStyle Crash Protection**: 에디터 컴파일 및 초기화 시 발생하는 `GUIStyle/EditorStyles` 관련 `NullReferenceException` 해결을 위해 모든 커스텀 에디터에 `GUI.skin` 체크 방어 코드 적용.
- **Lazy Logger Initialization**: `CDLogger`의 정적 생성자를 제거하고 지연 초기화(Lazy Init) 방식으로 변경하여 에디터 부팅 시점의 리소스 로드 충돌 방지.
- **Runtime-Safe UI Initialization**: `TamaSlot`, `ProfileUI` 등 실제 사진 촬영이 필요한 UI 요소에 `Application.isPlaying` 체크를 강화하여 에디터 모드에서의 불필요한 시스템 호출 차단.

### UI/UX Refactoring & Final Architecture (2026-04-27 Updates)
- **Bipolar Personality Spectrum**: 
    - **GaugeUI Extension**: 중앙(0.5)을 기점으로 양옆으로 차오르는 `Bipolar` 모드 구현. `FillLeft`, `FillRight` 개별 제어 및 `Pointer` 연동 지원.
    - **Automatic Width Calculation**: 포인터 이동 범위를 런타임에 `RectTransform.rect.width` 기반으로 자동 계산하여 해상도 대응 및 1:1 이동 비율 보장.
    - **Visual Alignment**: `Horizontal Layout Group`과 `LayoutElement`를 활용한 50:50 분할 구조 최적화.
- **UI Lifecycle Standardization**:
    - **BaseUI Integration**: `TabPage`가 `BaseUI`를 상속하도록 구조 개편. 모든 탭 페이지(`TamaStatusPage`, `TamaManagePage`, `EggEncyclopediaPage`)에 `OnInit`, `UpdateUI` 생명주기 적용.
    - **Instant Data Sync**: `TamaDetailPopup`에서 페이지를 먼저 활성화(`SetPage`)한 뒤 데이터를 주입하는 순서로 교정하여, 비활성 상태에서의 텍스트 갱신 누락 문제 해결.
- **TamaDetailPopup 30:70 Compressed Layout**: 
    - **Upper (30% - Fixed Header)**: 좌측(Portrait), 우측(Name, Job, HP/Energy/Stress)의 콤팩트한 배치로 하단 공간 확보.
    - **Lower (70% - Data Area)**: `TamaStatusPage`와 `TamaManagePage` 2탭 시스템 확정.
- **Unified Status Page (Data Integration)**:
    - **Personality Spectrums**: 성격 4축을 바이폴라 게이지로 시각화하여 '성능'이 아닌 '성향'임을 강조.
    - **Parallel Layout**: 성격 게이지와 6축 레이더 차트(주스탯)를 좌우로 병렬 배치하여 가독성 및 공간 효율 극대화.
- **GaugeUI Implementation Guide**:
    - **Survival Stats**: `SetGauge(ratio)`를 호출하여 실시간 상태 반영.
    - **Personality**: 중앙(0.5)을 기점으로 양방향으로 뻗어 나가는 시각적 성향 표현 방식으로 활용.

### UI Architecture & Detail Popup Refactoring (2026-04-29 Updates)
- **Decoupled Page Navigation**: 
    - **BasePageController**: 버튼 의존성이 없는 순수 페이지 전환 관리 클래스 신설.
    - **Direct Tab Management**: `TabPageController`가 `CDToggleButtonGroup` 없이 `TabPageInfo`를 통해 버튼과 페이지를 1:1로 직접 관리하도록 개편하여 에디터 설정 편의성 극대화.
    - **Manual Toggle Support**: `CDToggleButton`에 `AutoToggle` 옵션을 추가하여 외부 컨트롤러에서 비주얼 상태를 완벽히 제어 가능하도록 개선.
- **TamaDetailPopup 3-Tab System**:
    - **Status (상태)**: 성격 4축, 6축 레이더 차트, 상세 전투/작업 스탯, **4개 고정 패시브 슬롯**(종족/랜덤/선택) 배치.
    - **Inventory (가방)**: 장비 슬롯(머리/몸통/무기/장신구), 가방 그리드, **골드/대출금 정보**, **무게(Weight) 게이지** 통합.
    - **Manage (관리)**: 전직 및 관리 기능 유지.
- **Fixed Passive Display**:
    - 패시브 스킬 리스트를 확장성 있는 풀링 방식으로 유지하되, UI상으로는 무조건 4개의 슬롯(Fixed, Random x2, Elective)을 노출하여 시각적 안정성 및 성장 기대감 부여.
- **Data-Driven Inventory**: 
    - `TamaData`의 인벤토리 리스트와 무게 제한(STR/직업 보너스 반영)을 실시간으로 UI 게이지에 연동.
- **Centralized Enum Management (GameEnums)**:
    - **Global Enum Consolidation**: 프로젝트 전반에 흩어져 있던 30여 개의 Enum을 `Assets/01.Scripts/CDMiddle/Data/GameEnums.cs` 단일 파일로 통합.
    - **Namespace Cleanup**: 모든 공통 Enum을 글로벌 네임스페이스로 이동하여 접근성을 극대화하고 코드 복잡도 감소.
    - **Equipment Spectrum**: 신규 `EquipmentType` (Head, BodyArmor, Weapon, Accessory)을 정의하여 체계적인 장비 시스템 기반 마련.
- **Unified Inventory & Currency System**: 
    - **Currency as Items**: `ItemType.Currency`를 추가하여 골드 및 특수 재화를 일반 아이템과 동일한 시스템(`PlayerInventoryUtil`)으로 통합.
    - **Universal ItemBarUI**: 특정 아이템 ID만 지정하면 아이콘과 현재 보유량을 자동으로 추적하여 표시하는 범용 재화 바 구현. `InventoryUpdateEvent`를 통한 실시간 UI 갱신 지원.
- **Inventory UI Refactoring**:
    - **InventoryPopup Implementation**: `TabPageController`를 활용한 탭 시스템(전체, 소모품, 알 등) 기반 인벤토리 팝업 완성.
    - **Generic InventoryPage**: 특정 `ItemType` 필터를 적용하여 아이템 목록을 출력하는 범용 그리드 페이지 구현.
    - **Lifecycle Standardization**: 팝업 및 UI 요소의 이벤트 구독/해제 시점을 `Show()`와 `Hide()`로 통일하여 프로젝트 컨벤션 준수 및 안정성 확보.
- **Utility Enhancement**:
    - **GetItemCount**: `PlayerInventoryUtil`에 아이템 ID 기반 보유량 확인 헬퍼 메서드 추가.

### Quest & Content Unlock System Optimization (2026-05-10 Updates)
- **Robust Quest Progression**:
    - **Async Sequence Control**: 퀘스트 완료 시 '해금 연출 -> 다이얼로그 -> 보상 팝업'이 순차적으로 실행되도록 `ProcessCompleteSequence` 비동기 로직 구현.
    - **Placement Conflict Fix**: 건물 배치 완료 직후 팝업이 떠서 배치가 꼬이는 현상을 방지하기 위해 `UniTask.Yield()` 기반의 한 프레임 지연 실행 도입.
    - **Detailed Event Handling**: `HatchCompleteEvent`에 `HatchEventType` (Finished, Claimed, Canceled)을 추가하여 부화/인구수 퀘스트의 카운팅 정확도 확보.
    - **Quest Navigation (Shortcut)**: `QuestDetailPopup`에 '바로가기' 버튼을 추가하고, 퀘스트 타입에 따라 적절한 UI(건축, 부화소, 던전 목록)로 자동 안내하는 내비게이션 로직 구현.
- **Expanded Quest Types & Logic**:
    - **Dungeon Clear Tracking**: `DungeonClearEvent`를 신설하여 던전 탐험 성공 시 퀘스트 진척도가 자동으로 갱신되도록 연동.
    - **Cumulative Progress Management**: 부화 및 던전 클리어와 같은 누적형 퀘스트를 위해 `PlayerData.QuestProgress` 기반의 실시간 트래킹 로직 안정화.
    - **Recursive Inventory Handling**: `PlayerInventoryUtil.AddItem`을 개선하여 아이템 획득 시 MaxStack을 초과할 경우 자동으로 다음 슬롯을 생성하는 재귀적 로직 구현.
- **Dialogue & UI Stability**:
    - **Dialogue Safety Net**: 종료 다이얼로그 데이터가 없거나 에러가 발생해도 퀘스트 시퀀스가 멈추지 않고 보상/다음 퀘스트로 넘어가도록 방어 코드 강화.
    - **Standardized Save Point**: 퀘스트 완료 및 보상 지급 즉시 `SaveData()`를 호출하여 예기치 못한 종료 시에도 진행도가 보존되도록 개선.
- **Market & Narrative Polishing**:
    - **Lord as Market Maker**: 타마의 전리품 매입 및 재고 판매가 실제 유저 인벤토리와 연동되는 시장 경제 루프 완성.
    - **Dungeon Feedback Loop**: `DungeonResultPopup`을 통해 탐험 종료 후 획득한 전리품과 골드 정보를 유저에게 화려하게 브리핑.
    - **Intelligent History Logs**: 마을 역사 기록 시 raw ID를 감지하여 '부화소', '울창한 숲' 등 로컬라이징된 실제 이름으로 변환하여 표시하는 폴리싱 로직 적용.

## 6. AI Agent Mandates (CRITICAL)
1.  **임의 판단 금지**: 사용자가 지시한 내용 외에 임의로 기능을 추가하거나 할루시네이션에 기반한 데이터(예: 존재하지 않는 스탯)를 절대 생성하지 않는다.
2.  **철저한 근거 기반**: 작업 전 반드시 관련 코드(`StatType` 등)와 기획 문서(`Docs/Design/*.md`)를 교차 검증한다.
3.  **불확실성 해결**: 이해가 되지 않거나 데이터/코드 간의 불일치가 발견되는 등 '확실하지 않은 상황'에서는 독단적으로 실행하지 않고, 반드시 사용자에게 되물어 확인을 거친다.
4.  **특수 명령 ("정리해줘!")**: 사용자가 "정리해줘!"라고 요청하면, 현재까지의 작업 진행 상황을 `gemini.md`의 `Work Progress` 섹션과 관련 기획 문서에 즉시 동기화한다.
5.  **Core Modification**: `CDCore` 또는 `CDMiddle` 수정 시 반드시 사전에 설명하고 허가를 받는다.
6.  **Coding Style**: 필드는 `m_`, 파라미터는 `_` 접두어를 사용하며 `CDLogger`를 활용한다.

