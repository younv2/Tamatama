# 타마 캐릭터 생성 시스템 설계서 (Character Generation System)

## 1. 시스템 개요
본 시스템은 모든 타마(Tamatama)가 생성 시점에 고유한 개성을 부여받는 **'완전 랜덤 캐릭터 생성'** 시스템이다. 부화(Hatching)라는 시간 기반의 기다림이 캐릭터의 '종합 등급(Overall Grade)'과 '외형 유전자(Visual DNA)'로 변환되는 메커니즘을 핵심으로 한다.

---

## 2. 캐릭터 데이터 구조 (Character Data)

### 2.1. 핵심 식별자 (Enum 기반)
모든 주요 데이터는 문자열 매직 넘버를 배제하고 Enum으로 관리하여 타입 안정성을 확보한다.
- **RaceType**: `None`, `Human`, `Devil`, `Golem`, `Slime`, `ALL(99)`
- **StatGrade**: `F(0)` ~ `SSS(8)`
- **VisualPartType**: `Body`, `Eyes`, `Hair`, `FaceHair`, `Helmet`, `Cloth`, `Armor`, `Pants`, `Back`, `Weapon`
- **SkillType**: `Passive`, `Active`

### 2.2. 종합 등급 (Overall Grade)
- 캐릭터의 가치를 한눈에 보여주는 지표.
- **계산 방식**: 6대 주스탯(STR, AGI, INT, LUK, VIT, END)의 등급 점수(0~8점)를 합산하여 평균을 낸 뒤 반올림하여 결정.

### 2.3. 성격 및 성향 (Personality & T-Code)
타마는 태어날 때 고유한 4가지 성격 수치를 부여받으며, 이는 직업 적성과 행동 패턴의 근간이 된다.
- **성격 4대 축 (Fixed Personality)**:
    1. **Boldness (대담함)**: 위험 감수 및 전투 선호도. 
    2. **Efficiency (효율성)**: 작업 속도 및 품질 집착.
    3. **Sociability (사회성)**: 협동 및 시민 대응 능력.
    4. **Mindset (규율성/도덕성)**: 사회적 규범 준수 의지. (High: 질서/안정, Low: 본능/편법)

- **변동 상태 필드 (Status)**:
    - **Morale (사기/정신상태)**: 현재의 심리적 건강도. 던전 패배, 굶주림 등으로 하락하며, 휴식으로 회복. `Morale`이 낮아지면 작업 효율이 급감하고 범죄 확률이 증가함.

---

## 6. 직업 및 전직 시스템 (Job & Advancement)

### 6.1. 무직 (Novice) 단계
- 모든 타마는 '무직' 상태로 태어나며, 기초 스탯을 쌓은 후 자신의 성격에 맞는 직업으로 전직한다.

### 6.2. 직업별 활동 영역 (Job Roles)
- **던전 파티 (Dungeon Explorers)**:
    - **모험가 (Adventurer)**: 주력 전투 및 함정 파악.
    - **짐꾼 (Porter)**: 전리품 수송 특화. (파티 화력 감소 대신 획득량 증가)
- **마을 전용 (Village Supporters)**:
    - **경찰, 대장장이, 요리사, 학자, 음유시인, 상인, 의사, 농부, 건축가, 연금술사, 신관, 정찰병**: 마을 인프라 제공 및 던전 본대 간접 지원. 던전 입장 불가.

### 6.3. 주요 직업군 (Jobs) 및 성격 변주
모든 직업은 `Mindset` 수치에 따라 행동 양식이 갈라진다.
1. **모험가**: 정직한 탐험(High) vs 지름길 탐색 및 보상 횡령(Low).
2. **경찰**: 공정한 법 집행(High) vs 비리 경찰 및 범죄 묵인(Low).
3. **대장장이**: 장인 정신 및 고품질(High) vs 날림 제작 및 속도 중시(Low).
4. **요리사**: 영양식 버프(High) vs 정크푸드 및 사기 회복(Low).
5. **학자**: 안정적 연구(High) vs 금지된 실험 및 속도 폭발(Low).
... (기타 상인, 의사, 농부, 건축가 등 14종 전문 직업군 존재)

---

## 3. 부화 및 생성 로직 (Hatching Process)
... (기존 로직 동일) ...
