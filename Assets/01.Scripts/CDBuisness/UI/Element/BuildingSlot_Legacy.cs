/*
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CD.Core;
using CD.Core.UGUI;

/// <summary>
/// 嫄댁꽕 ?앹뾽 由ъ뒪?몄쓽 媛쒕퀎 ??ぉ???대떦?섎뒗 ?щ’. BaseSlot???곸냽諛쏆븘 ?대┃ ?대깽?몃? 愿由ы빀?덈떎.
/// </summary>
public class BuildingSlot_Legacy : BaseSlot
{
    [SerializeField] private TMP_Text m_NameText;
    [SerializeField] private TMP_Text m_SizeText;
    [SerializeField] private TMP_Text m_CostText;
    [SerializeField] private Image m_IconImage;

    private BuildingSettingDataElement m_Data;

    public void Init(BuildingSettingDataElement _data)
    {
        m_Data = _data;
        
        SetClickEvent();
        Init(); // BaseSlot??珥덇린???몄텧
    }

    public override void OnInit()
    {
        // ?꾩슂??珥덇린??濡쒖쭅
    }

    public override void UpdateUI()
    {
        if (m_Data == null) return;

        m_NameText.text = m_Data.Name;
        m_SizeText.text = $"{m_Data.GetSize().x}x{m_Data.GetSize().y}";
        
        if (m_Data.Costs.Count > 0)
        {
            m_CostText.text = $"{m_Data.Costs[0]} {m_Data.CostTypes[0]}";
        }
        else
        {
            m_CostText.text = "Free";
        }
    }

    private void SetClickEvent()
    {
        SetOnClickCallback(OnClick);
    }

    private void OnClick(BaseSlot _slot)
    {
        if (m_Data == null) return;

        // 1. 諛곗튂 紐⑤뱶 ?쒖옉
        PlacementManager.Instance.StartPlacement(m_Data.Id, m_Data.GetSize());
        
        // 2. ?앹뾽 ?リ린
        UIManager.Instance.ClosePopup<BuildingPopup>();
        
        CDLogger.Log($"{m_Data.Name} 諛곗튂 紐⑤뱶 ?꾪솚", CDLogType.UI);
    }
}

*/
