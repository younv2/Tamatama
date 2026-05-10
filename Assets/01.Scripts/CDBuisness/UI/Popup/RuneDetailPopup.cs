using CD.Core;
using UnityEngine;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// 룬 상세 정보를 보여주는 팝업
/// </summary>
public class RuneDetailPopup : BasePopup
{
    [Header("[UI Components]")]
    [SerializeField] private ItemSlot m_RuneSlot;
    [SerializeField] private TextUI m_RuneName;
    [SerializeField] private TextUI m_RuneLevel;
    [SerializeField] private TextUI m_RuneShapeText;
    [SerializeField] private TextUI m_SetTypeText;
    
    [Header("[Stats Area]")]
    [SerializeField] private TextUI m_SubStatsText; // 여러 줄로 표시할 텍스트UI

    [Header("[Buttons]")]
    [SerializeField] private CDButton m_EquipBtn;
    [SerializeField] private CDButton m_EnhanceBtn;

    private RuneInventoryItemData m_RuneData;

    public override void OnPopupInit()
    {
        // 슬롯 자체 클릭 이벤트 제거
        m_RuneSlot.SetOnClickCallback(null);
        
        m_EquipBtn?.SetOnClickCallback(OnClickEquip);
        m_EnhanceBtn?.SetOnClickCallback(OnClickEnhance);
    }

    public void SetRuneData(RuneInventoryItemData _runeData)
    {
        m_RuneData = _runeData;
        UpdateUI();
    }

    public override void UpdateUI()
    {
        if (m_RuneData == null) return;

        // 1. 기본 정보 갱신
        m_RuneSlot.SetItem(m_RuneData);
        m_RuneName.text = LocalizingManager.Instance.GetText(LocalizationCategory.ItemName, m_RuneData.Id);
        m_RuneName.color = ((StatGrade)m_RuneData.Grade).GetColor();
        
        if (m_RuneLevel != null) m_RuneLevel.text = $"+{m_RuneData.Level}";
        if (m_RuneShapeText != null) m_RuneShapeText.text = $"슬롯 모양: {m_RuneData.Shape}";
        if (m_SetTypeText != null) m_SetTypeText.text = $"세트: {m_RuneData.SetType}";

        // 2. 부옵션 리스트 갱신
        if (m_SubStatsText != null)
        {
            StringBuilder sb = new StringBuilder();
            if (m_RuneData.SubStats.Count > 0)
            {
                foreach (var sub in m_RuneData.SubStats)
                {
                    string sign = sub.Value >= 0 ? "+" : "";
                    string unit = sub.IsPercent ? "%" : "";
                    sb.AppendLine($"• {sub.StatType}: {sign}{sub.Value}{unit}");
                }
            }
            else
            {
                sb.AppendLine("부옵션 없음");
            }
            m_SubStatsText.text = sb.ToString();
        }

        // 3. 잠금 상태 처리 (강화 실패 시)
        if (m_EnhanceBtn != null)
        {
            m_EnhanceBtn.interactable = !m_RuneData.IsLocked;
        }
    }

    private void OnClickEquip(CDButton _btn)
    {
        // TODO: 장착 로직 연동 (현재 선택된 타마가 있을 경우)
        CDLogger.Log("룬 장착 시도", CDLogType.UI);
    }

    private void OnClickEnhance(CDButton _btn)
    {
        // TODO: 룬 강화 팝업 열기
        CDLogger.Log("룬 강화 시도", CDLogType.UI);
    }
}
