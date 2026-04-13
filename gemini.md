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

### AI & Interaction System
- **Dynamic Interaction Fix**: 건물의 효과(`InteractionEffects`)와 비용(`UsageCost`)이 딕셔너리로 개편됨에 따라, `TamaObject`가 다중 효과를 한 번에 적용받을 수 있도록 상호작용 로직 업데이트.
- **Hatch System Logic**: 종족 데이터의 `ReqParts`가 문자열 리스트로 변경됨에 따라 부화 시 외형 DNA를 결정하는 로직 수정.

---

## 6. AI Agent Mandates
1. **특수 명령 ("정리해줘!")**: 사용자가 "정리해줘!"라고 요청하면, 현재까지의 작업 진행 상황을 `gemini.md`의 `Work Progress` 섹션과 관련 기획 문서(`Docs/Design/*.md`)에 즉시 동기화하고 정리해야 함.
2. **Core Modification**: Explain and ask permission before modifying `CDCore` or `CDMiddle`.
3. **Coding Style**: Follow `m_` prefix for private fields and `_` for parameters. Use `CDLogger`.
4. **Version Consistency**: Do not jump versions in file headers without permission.
5. **Validation**: Always verify changes by running/checking relevant systems.
