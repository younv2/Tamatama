# 타마 캐릭터 생성 시스템 설계서 (Character Generation System)

## 1. 시스템 개요
본 시스템은 모든 타마(Tamatama)가 생성 시점에 고유한 개성을 부여받는 **'완전 랜덤 캐릭터 생성'** 시스템이다. 부화(Hatching)라는 시간 기반의 기다림이 캐릭터의 '종합 등급(Overall Grade)'과 '외형 유전자(Visual DNA)'로 변환되는 메커니즘을 핵심으로 한다.

---

## 2. 캐릭터 데이터 구조 (Character Data)

### 2.1. 핵심 식별자 (Enum 기반)
모든 주요 데이터는 문자열 매직 넘버를 배제하고 Enum으로 관리하여 타입 안정성을 확보한다.
- **RaceType**: `None`, `Human`, `Devil`, `Golem`, `ALL(99)`
- **StatGrade**: `F(0)` ~ `SSS(8)`
- **VisualPartType**: `Body`, `Eyes`, `Hair`, `FaceHair`, `Helmet`, `Cloth`, `Armor`, `Pants`, `Back`, `Weapon`
- **SkillType**: `Passive`, `Active`

### 2.2. 종합 등급 (Overall Grade)
- 캐릭터의 가치를 한눈에 보여주는 지표.
- **계산 방식**: 6대 주스탯(STR, AGI, INT, LUK, VIT, END)의 등급 점수(0~8점)를 합산하여 평균을 낸 뒤 반올림하여 결정.
- **활용**: 인벤토리 슬롯 등급 표시(색상), 외형 파츠 당첨 범위 결정.

### 2.3. 성향 코드 (T-Code)
4개 축의 수치(0~100)를 조합하여 16가지 성격 유형 중 하나를 결정한다.
- **Axes**: Boldness(B/C), Efficiency(S/T), Sociability(L/I), Mindset(O/P)
- **Trauma**: 특정 이벤트(방출 취소 등) 발생 시 성향 수치가 동적으로 변화하며 이스터에그 성격 유형으로 변할 수 있음.

---

## 3. 부화 및 생성 로직 (Hatching Process)

### 3.1. 스탯 롤링 (Stat Rolling)
- **시간 가중치**: 부화 완료까지 걸린 총 시간(`TotalHatchTime`)이 길수록 고등급 스탯 확률 계수(`GradeFactor`)가 유리하게 작용.
- **독립 시행**: 6개 스탯은 각각 독립적으로 등급이 결정되며, 종족별 `BaseStats`에 등급별 배율을 곱해 최종 수치를 산출.

### 3.2. 외형 결정 (Visual DNA & Visual Pool)
타마의 외형은 종족, 등급, 그리고 **부화한 알의 종류**에 따라 결정된다.
- **필터링 조건**:
    1. **카테고리 일치**: `Eyes`, `Hair`, `Body` 등 필수 파츠 순회.
    2. **종족 제한**: 파츠의 `RaceLimit`에 해당 종족 혹은 `ALL` 포함 여부.
    3. **등급 범위**: 캐릭터의 `OverallGrade`가 파츠의 `MinGrade` ~ `MaxGrade` 사이.
    4. **비주얼 풀(Visual Pool)**: 부화에 사용된 알(`Egg.json`)의 `VisualPool` 식별자가 파츠의 `VisualPool` 리스트에 포함되어야 함. (예: 일반 알은 'Basic' 풀만, 전설 알은 'Premium' 풀까지 포함)
- **바디 랜덤화**: 기존 고정 방식에서 탈피하여 `Body` 카테고리 역시 `VisualDNA` 시스템에 편입됨으로써 종족 내에서도 다양한 피부색과 체형이 랜덤하게 결정됨.

### 3.3. 스킬 부여
- **고정 스킬**: 종족 데이터에 정의된 `FixedSkill` 1종 확정 부여.
- **랜덤 스킬**: 전역 스킬 풀 중 `IsRandomGetWhenHatch`가 `true`인 스킬 중 중복 없이 2종 무작위 부여.

---

## 4. 데이터 동기화 및 관리 (Data Pipeline)

### 4.1. ID 디커플링 (TargetId 시스템)
- **아이템 ID vs 데이터 ID**: 인벤토리의 아이템(`Item.json`)과 실제 부화 정보(`Egg.json`)를 분리 관리.
- **참조 방식**: 부화 완료 시 `Item.TargetId`를 조회하여 연결된 `Egg.json` 데이터를 가져옴으로써 확장성을 확보.

### 4.2. 리소스 로드
- 모든 외형 파츠는 **Addressables** 시스템을 통해 비동기(`UniTask`)로 로드한다.
- `Images/Character/Costume/{Category}/{Id}.png` 규칙에 따라 리소스를 자동 매칭한다.

---

## 5. UI/UX 사양

### 5.1. 캐릭터 상세 정보 (TamaDetailPopup)
- **Status Tab**: 6대 스탯 육각형 레이더 차트 및 T-Code 성향 바 시각화.
- **Detail Tab**: 주스탯에 의해 계산된 상세 파생 스탯(공격력, 이동속도 등) 표시.
- **Equip Tab**: 장착 중인 아이템 관리. (향후 비주얼 DNA에서 독립된 장비 시스템으로 전환 예정)
