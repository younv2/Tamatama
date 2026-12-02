using System;
using System.Collections.Generic;

[Serializable]
public class EggCollectionSettingData
{
    // 수집률 구간별 보너스 데이터 (리스트로 관리하며 적절한 구간을 찾음)
    public List<EggCollectionMilestoneData> Milestones = new();
}

[Serializable]
public class EggCollectionMilestoneData
{
    public float MinPercent;     // 이 수집률 이상일 때 적용 (0 ~ 100)
    public float TimeReduceRate; // 부화 시간 단축 비율 (0.0 ~ 1.0)
    public float GradeBonus;     // 등급 확률 가중치
    public string InfoUnlock;    // 기획용 가이드 (어떤 정보가 해금되는 구간인지)
}
