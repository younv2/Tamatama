using CD.Core;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;

public class TamaDetailPopup : BasePopup
{
    [Header("[Common Info]")]
    [SerializeField] private TextUI m_NameText;
    [SerializeField] private TextUI m_LevelText;
    [SerializeField] private TextUI m_TCodeText; // 성격 이름 표시용
    [SerializeField] private Image m_PortraitImg; // 캐릭터 전신 샷

    [Header("[Tab 1: Adventure & Equipment]")]
    [SerializeField] private GameObject m_AdventurePage;
    [SerializeField] private Image[] m_EquipSlots; // 무기, 갑옷, 반지, 목걸이 등

    [Header("[Tab 2: Capability & Skills]")]
    [SerializeField] private GameObject m_CapabilityPage;
    [SerializeField] private RadarChart m_StatChart;
    [SerializeField] private TextUI[] m_StatGradeTexts; // STR, AGI... 등급 텍스트
    [SerializeField] private TextUI[] m_StatValueTexts; // STR, AGI... 수치 텍스트
    [SerializeField] private SkillSlot m_SkillSlotPrefab;
    [SerializeField] private Transform m_SkillContainer;

    private TamaData m_Data;
    private SimpleObjectPool<SkillSlot> m_SkillPool = new();

    public override void OnPopupInit()
    {
        m_SkillPool.Init(m_SkillSlotPrefab, m_SkillContainer);
        m_SkillSlotPrefab.gameObject.SetActive(false);
    }

    public void SetData(TamaData _data)
    {
        m_Data = _data;
        UpdateUI();
    }

    public override void UpdateUI()
    {
        if (m_Data == null) return;

        // 1. 공통 정보 갱신
        m_NameText.text = m_Data.Name;
        m_LevelText.text = $"Lv.{m_Data.Level}";
        
        var pType = m_Data.Tendency.GetPersonalityType();
        m_TCodeText.text = $"[ {pType.GetLocalizedName()} ]";

        // 2. 캐릭터 외형 로드 (DNA 기반 - 현재는 간단히 색상/스프라이트 처리)
        // LoadPortraitAsync().Forget();

        // 3. 탭 데이터 갱신
        UpdateAdventureTab();
        UpdateCapabilityTab();
    }

    private void UpdateAdventureTab()
    {
        // 장비 아이콘 로드 로직 (나중에 인벤토리와 연동)
        foreach (var slot in m_EquipSlots)
        {
            // 빈 슬롯 처리
            // slot.sprite = null; 
        }
    }

    private void UpdateCapabilityTab()
    {
        // 레이더 차트 갱신
        UpdateStatChart();

        // 스탯 등급 및 수치 텍스트 갱신
        UpdateStatTexts();

        // 스킬 목록 갱신
        m_SkillPool.ReleaseAll();
        foreach (var skillId in m_Data.FixedSkills)
        {
            var slot = m_SkillPool.Get();
            slot.SetData(skillId); // 스킬 데이터 연결
        }
    }

    private void UpdateStatChart()
    {
        if (m_StatChart == null) return;

        int maxGradeVal = (int)StatGrade.SSS; 
        m_StatChart.UpdateGridLevels(maxGradeVal);

        var statTypes = (StatType[])Enum.GetValues(typeof(StatType));
        float[] stats = new float[statTypes.Length];
        string[] statsName = new string[statTypes.Length];
        
        for (int i = 0; i < statTypes.Length; i++)
        {
            StatType type = statTypes[i];
            statsName[i] = type.ToString();
            
            if (m_Data.Stats != null && m_Data.Stats.AllStats.TryGetValue(type, out var stat))
            {
                stats[i] = (int)(stat.Grade + 1) / (float)(maxGradeVal + 1);
            }
            else stats[i] = 0.1f;
        }
        m_StatChart.UpdateElements(stats, statsName);
    }

    private void UpdateStatTexts()
    {
        // 인스펙터에서 STR, AGI, INT, LUK, VIT, END 순서대로 배열에 넣었다고 가정
        StatType[] order = { StatType.STR, StatType.AGI, StatType.INT, StatType.LUK, StatType.VIT, StatType.END };
        
        for (int i = 0; i < order.Length; i++)
        {
            if (i >= m_StatGradeTexts.Length) break;
            
            if (m_Data.Stats.AllStats.TryGetValue(order[i], out var stat))
            {
                m_StatGradeTexts[i].text = stat.Grade.ToString();
                m_StatValueTexts[i].text = stat.Value.ToString("F0");
            }
        }
    }

    public override void Hide()
    {
        m_SkillPool.ReleaseAll();
        base.Hide();
    }
}
