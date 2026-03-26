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
- **UI System (UI Toolkit Migration)**: 
  - **Main System**: Namespace `CD.Core.UIToolkit`. 모든 팝업 및 GNB/HUD가 UI Toolkit으로 전환됨.
  - **Base Classes**: 
    - `BaseUI`: `Show/Hide` 및 `UpdateUI` 가상 메서드 포함. 레이아웃 확정 후 실행 보장.
    - `BasePopup`: `censor` 요소를 통한 외곽 클릭 닫기 지원. 스택 기반 관리.
  - **Managers**: 
    - `UIManager`: 비동기 로딩(`ShowPopupAsync`), 스택 관리, 시각적 계층(`BringToFront`) 관리.
- **Resource**: `ResourcesSystem` (Addressables + UniTask).
- **Data**: `DataManager` (GameData, PlayerData). `SaveManager` (JSON persistence).
- **Patterns**: `Singleton<T>`, `EventBus`, `StateMachine`, `UniTask`.
- **Naming**: Fields `m_Field`, Params `_Param`, Methods `PascalCase`.

---

## 5. Work Progress (2026-03-26 Updates)

### UI 디자인 & 테마 (Navy Theme)
- **전체 테마 변경**: 모든 UI Toolkit 기반 팝업 및 HUD의 배경색을 **남색(Dark Navy: rgb(25, 35, 60))** 계열로 통일.
- **시각적 완성도**: 컨테이너와 보더에 남색 대비를 주어 현대적이고 깔끔한 심미성 확보.

### UI Toolkit 아키텍처 고도화
- **BasePopup 강화**: `censor`, `bg`, `background` 등 다양한 배경 이름을 지원하는 범용 클로즈 센서 로직 구현. `StopPropagation`을 통한 이벤트 전파 방지.
- **UIManager 스택 정교화**: 팝업 노출 시 시각적 최상단(`BringToFront`) 보장 및 최상단 팝업 우선 닫기 로직 정립.
- **UILoader 하이브리드 정리**: uGUI 기반 HUD를 UI Toolkit 버전으로 완전 대체.

### 부화장 시스템 (Hatch Station)
- **n각형 배치 알고리즘**: 부화기(Nest) 개수가 아닌 **전체 알 슬롯(Egg Slot)** 개수를 기준으로 n각형 좌표 계산.
- **정밀 좌표 보정**: `GeometryChangedEvent`를 통해 컨테이너 크기 확정 후 배치. `translate: -50%`를 사용하여 슬롯 중심점이 n각형 꼭지점에 정확히 일치하도록 구현.
- **슬롯 1개 예외 처리**: 슬롯이 1개일 경우 반지름을 0으로 설정하여 완벽한 중앙 배치 수행.

### 타마 관리 및 상세 정보
- **TamaPopup 리스트 최적화**: `Instantiate()` 시 발생하는 래퍼 요소 간섭을 제거하여 USS 스타일(`width: 48%`)이 정확히 적용되도록 수정.
- **데이터 바인딩**: 타마 목록 클릭 시 `TamaDetailPopup`으로의 비동기 데이터 전달 로직 보강.

### 맵 & 인터랙션
- **TouchManager**: 건물 클릭 시 `BuildingDetailPopup` 자동 호출 로직 연결.
- **PlacementUI**: 건물 배치 모드 시 하단 전용 조작 UI(V/X) 연동 및 확인 버튼 활성화 제어.


---

## 6. AI Agent Mandates
1. **Core Modification**: Explain and ask permission before modifying `CDCore` or `CDMiddle`.
2. **Coding Style**: Follow `m_` prefix for private fields and `_` for parameters. Use `CDLogger`.
3. **Version Consistency**: Do not jump versions in file headers without permission.
4. **Validation**: Always verify 변화에 따른 UI 레이아웃과 데이터 바인딩 정상 작동 여부를 확인.
--- End of Context from: gemini.md ---
