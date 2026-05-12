# Tamatama (타마타마)
**자율 AI와 살아있는 경제가 공존하는 타마 마을 시뮬레이션**

타마타마는 고유한 성격을 가진 AI(타마)들이 스스로 판단하고 경제 활동을 하며, 유저(영주)와 상호작용하는 생태계 시뮬레이션 게임입니다.

## 🚀 핵심 시스템
- **Balanced 2-Axis AI**: 규율성(Integrity)과 도전성(Audacity)의 조합으로 결정되는 자율 행동 시스템.
- **Market Maker Economy**: 영주가 전리품을 매입/판매하며 수수료를 얻는 독특한 경제 구조. (시세 변동 시스템 적용)
- **Dungeon Expedition**: 실시간 비동기 시뮬레이션 기반의 던전 탐험 및 전리품 획득.
- **Village Ecosystem**: 타마 간의 상호작용 및 방문객 유입을 통한 역동적인 사회 시뮬레이션.

## 🛠 Tech Stack
- **Engine**: Unity 6 (2023.x) / URP
- **Language**: C# (Style: `m_Field`, `_param`, `localVariable`)
- **Async**: UniTask (Async/Await optimization)
- **Asset Management**: Addressables System
- **Framework**: CDCore (Custom MVC/Singleton based framework)
- **Data Source**: Google Sheets (Remote JSON Sync)

## 📁 Directory Structure
- `Assets/01.Scripts/CDCore`: 프로젝트 프레임워크 및 유틸리티
- `Assets/01.Scripts/CDMiddle`: 공유 데이터, 열거형, 네트워크 패킷 정의
- `Assets/01.Scripts/CDBusiness`: 실제 게임 콘텐츠 로직 (AI, Dungeon, Shop 등)
- `Assets/02.Resources/Remote`: 구글 시트에서 동기화된 리모트 데이터
- `Docs/Design`: 시스템 기획 및 상세 설계 문서

## 📜 기획 문서
상세한 시스템 설계 및 기획 내용은 [Docs/Design](./Docs/Design) 폴더를 참조하세요.
