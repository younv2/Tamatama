# 타마 캐릭터 생성 시스템 설계서 (Character Generation System)

## 1. 시스템 개요
본 시스템은 모든 타마(Tamatama)가 생성 시점에 고유한 개성을 부여받는 **'완전 랜덤 캐릭터 생성'** 시스템이다. 부화(Hatching)라는 시간 기반의 기다림이 캐릭터의 '종합 등급(Overall Grade)'과 '외형 유전자(Visual DNA)'로 변환되는 메커니즘을 핵심으로 한다.

---

## 2. 캐릭터 데이터 구조 (Character Data)

### 2.1. 핵심 식별자 (Enum 기반)
모든 주요 데이터는 문자열 매직 넘버를 배제하고 Enum으로 관리하여 타입 안정성을 확보한다.
- **RaceType**: `None`, `Human`, `Devil`, `Golem`, `ALL(99)`
- **StatGrade**: `F(0)` ~ `SSS(8)`
- **VisualPartType**: `BaseBody`, `Eyes`, `Hair`, `Mouth`, `Horn`, `Wings`, `Cloth`, `Aura` 등
- **SkillType**: `Passive`, `Active`

### 2.2. 종합 등급 (Overall Grade)
- 캐릭터의 가치를 한눈에 보여주는 지표.
- **계산 방식**: 6대 스탯(STR, AGI, INT, LUK, STA, END)의 등급 점수(0~8점)를 합산하여 평균을 낸 뒤 반올림하여 결정.
- **활용**: 인벤토리 슬롯 등급 표시(색상), 외형 파츠 당첨 범위 결정.

### 2.3. 성향 코드 (T-Code)
4개 축의 수치(0~100)를 조합하여 16가지 성격 유형 중 하나를 결정한다.
- **Axes**: Boldness(B/C), Efficiency(S/T), Sociability(L/I), Mindset(O/P)
- **Codes**: L (Social), I (Independent)
- **Trauma**: 특정 이벤트(방출 취소 등) 발생 시 성향 수치가 동적으로 변화하며 이스터에그 성격 유형으로 변할 수 있음.

---

## 3. 부화 및 생성 로직 (Hatching Process)

### 3.1. 스탯 롤링 (Stat Rolling)
- **시간 가중치**: 부화 완료까지 걸린 총 시간(`TotalHatchTime`)이 길수록 고등급 스탯 확률 계수(`GradeFactor`)가 유리하게 작용.
- **독립 시행**: 6개 스탯은 각각 독립적으로 등급이 결정되며, 종족별 `BaseStats`에 등급별 배율을 곱해 최종 수치를 산출.

### 3.2. 외형 결정 (Visual DNA)
타마의 외형은 종족과 등급에 따라 '자격 요건'을 갖춘 파츠들 중 가중치 랜덤으로 결정된다.
- **필터링 조건**:
    1. 카테고리 일치 (`Eyes`, `Hair` 등)
    2. 종족 제한 통과 (파츠의 `RaceLimit`에 내 종족 혹은 `ALL`이 포함됨)
    3. 등급 범위 통과 (캐릭터의 `OverallGrade`가 파츠의 `MinGrade` ~ `MaxGrade` 사이)
- **결과**: `OverallGrade`가 높을수록 시각적으로 화려한 파츠를 가질 확률이 물리적으로 보장됨.

### 3.3. 스킬 부여
- **고정 스킬**: 종족 데이터에 정의된 `FixedSkill` 1종 확정 부여.
- **랜덤 스킬**: 전역 스킬 풀 중 `IsRandomGetWhenHatch`가 `true`인 스킬 중 중복 없이 2종 무작위 부여.

---

## 4. 데이터 동기화 및 관리 (Data Pipeline)

### 4.1. 스마트 파싱 툴 (DataSyncerEditor)
구글 시트의 데이터를 JSON으로 변환할 때 다음의 특수 규칙을 지원한다.
- **그룹핑 (Grouping)**: 헤더에 `Base.STR`과 같이 점(`.`)을 사용하면 JSON의 계층 구조(`"Base": { "STR": 5 }`)로 자동 변환.
- **배열 (Array)**: 셀 내용에 `&&`를 사용하면 JSON 배열(`["PartA", "PartB"]`)로 자동 변환.
- **타입 추론**: 숫자, 불리언(True/False), 문자열을 파서가 자동으로 판단하여 변환.

### 4.2. 리소스 로드
- 모든 외형 파츠와 UI 아이콘은 **Addressables** 시스템을 통해 비동기(`UniTask`)로 로드한다.
- `PartId` 문자열을 기반으로 실제 에셋 경로를 찾아 렌더링한다.

---

## 5. UI/UX 사양

### 5.1. 인벤토리 및 슬롯
- **TamaSlot**: 등급별 전용 색상 테두리 및 등급 텍스트(S, SSS 등) 표시.
- **오브젝트 풀링**: 슬롯 재사용 시 클릭 이벤트 유실 방지 및 시각적 순서(`SiblingIndex`) 보장 로직 적용.

### 5.2. 캐릭터 상세 정보 (TamaDetailPopup)
- 6대 스탯의 등급과 수치를 시각화.
- T-Code 기반 성격 명칭 및 스킬 아이콘 리스트 표시.
