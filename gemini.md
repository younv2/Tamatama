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
- **Key Files**: `Race.json`, `Egg.json`, `Item.json`, `GlobalConfig.json`, `StatGrade.json`, `Personality.json`, `Skill.json`, `VisualParts.json`, `Building.json`
- **Data Sync**: Google Sheets -> Local JSON via `CD/DataSync/Sync Data` (Editor).
- **URL**: [Tamatama Data Sheet](https://docs.google.com/spreadsheets/d/1qoDld5j-F5qvgTxgeP1vj_Y9k6jr7uUFKo9dQnPN3u4/edit?gid=0#gid=0)
- **Note**: Use `no_ignore: true` for remote data. Do not manually edit JSON if sync is active.

---

## 3. Core Design Documents
- **[Character Generation System](Docs/Design/Character_Generation_System.md)**: Core logic for hatching, stats, and personalities.
- **[AI & Interaction System](Docs/Design/AI_Interaction_System.md)**: Behavior Tree logic and building interactions. (New)

---

## 4. Architecture & Technical Stack
- **Layers**: 
  - `CDCore` (`CD.Core`): Framework, UI base, Resource, Sound, **AI (BT)**.
  - `CDMiddle`: Data/Network logic.
  - `CDBusiness`: Game features, specific UI.
- **AI System**: **Behavior Tree (BT)** 기반 자율 행동 시스템.
- **UI System**: `UIManager` (Singleton). 
- **Resource**: `ResourcesSystem` (Addressables + UniTask).
- **Data**: `DataManager` (GameData, PlayerData). `SaveManager` (JSON persistence).
- **Naming**: Fields `m_Field`, Params `_Param`, Methods `PascalCase`.

---

## 5. Work Progress (2026-04-10 Updates)

### Character & Visual System
- **Visual DNA 2.0**: `Body`를 `VisualDNA` 시스템에 편입하여 종족 내 피부색/체형 랜덤화 구현.
- **Visual Pool**: 알(`Egg.json`)의 종류에 따라 출현 가능한 파츠 풀을 제한하는 필터링 시스템 도입.
- **Hatch Logic**: `Item.TargetId`를 통한 데이터 디커플링 해결.

### AI & Personality System (Refactored)
- **4-Axis Personality**: `Boldness`, `Efficiency`, `Sociability`, `Mindset` (Rule-following)의 4개 고정 축으로 성격 시스템 재편.
- **Dynamic Mindset Logic**: `Mindset`이 낮은 타마는 본능적 효율(지름길)과 암시장 이용에 강점이 있지만, 사기(`Morale`)가 낮을 때 범죄/돌발행동 확률이 증가하는 High Risk, High Reward 구조 도입.
- **Job & Advancement**: '무직'으로 시작하여 성격과 스탯에 따라 AI가 스스로 진로를 제안하거나 유저가 전직시키는 시스템 설계.
- **Job Data**: `Job.json`을 통해 모험가, 경찰, 대장장이, 짐꾼, 요리사, 학자, 음유시인, 상인, 의사, 농부, 건축가, 연금술사, 신관, 정찰병 등 14종 직업별 가중치 및 보너스 정의.

### Mobile Stability & Bug Fixes
- **Initialization Fix**: `GameSystem`에서 `#if UNITY_EDITOR`를 제거하여 모바일에서도 핵심 매니저들이 정상적으로 초기화되도록 수정.
- **Race Condition Resolve**: UI 로드 전 `UIManager`와 `ResourcesSystem`의 초기화 완료를 보장하여 캔버스 및 리소스 참조 오류 해결.
- **Async/Await Standardization**: `UIManager`, `DataManager`, `GameData`, `JsonParser` 등 주요 모듈의 `WaitForCompletion`(동기 호출)을 `UniTask` 기반 비동기 호출로 전환하여 모바일에서의 메인 루프 충돌 방지.

### Building & Interaction System
- **Dynamic Interaction**: 타마가 스스로 스탯을 체크하고 필요한 건물(여관, 식당, 오락실)을 찾아가 상호작용하는 로직 구현.
- **Dummy Resource Support**: 이미지가 없어도 `NormalEgg.png` 등을 활용해 배치 및 기능 작동이 가능하도록 설계.
- **Usage Cost**: 건물 이용 시 재화(Gold) 소모 및 효과(`EffectStat`, `EffectValue`) 적용 구조 마련.
- **Building Persistence (New)**: 건물 배치 정보를 `PlayerData`에 저장하고 로드 시 `GridManager`에서 자동으로 복구하는 시스템 구현.

### Data Stability & Bug Fixes
- **Stat Restoration Fix**: 데이터 로드 시 `VIT`, `END`가 0으로 잡혀 에너지가 0이 되던 타이밍 이슈 해결 (`RefreshAfterLoad` 도입).
- **Energy 0 Recovery**: 로드 시 에너지가 0인 경우(데이터 유실 또는 완전 소모) 최대치로 자동 보정하는 안전 로직 추가.
- **Compiliation Fix**: `StatGradeSettingData`의 필드명 불일치 및 오타 수정.

---

## 6. AI Agent Mandates
1. **특수 명령 ("정리해줘!")**: 사용자가 "정리해줘!"라고 요청하면, 현재까지의 작업 진행 상황을 `gemini.md`의 `Work Progress` 섹션과 관련 기획 문서(`Docs/Design/*.md`)에 즉시 동기화하고 정리해야 함.
2. **Core Modification**: Explain and ask permission before modifying `CDCore` or `CDMiddle`.
3. **Coding Style**: Follow `m_` prefix for private fields and `_` for parameters. Use `CDLogger`.
4. **Version Consistency**: Do not jump versions in file headers without permission.
5. **Validation**: Always verify changes by running/checking relevant systems.
