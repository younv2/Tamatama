using CD.Core;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TamaDetailPopup : BasePopup
{
    [Header("[Common Info]")]
    [SerializeField] private TextUI m_NameText;
    [SerializeField] private TextUI m_LevelText;
    [SerializeField] private TextUI m_TCodeText; 
    [SerializeField] private Image m_PortraitImg; 

    [Header("[Equipment Area (Top)]")]
    [SerializeField] private Image[] m_EquipSlots; 

    [Header("[Sub Interaction Area]")]
    [SerializeField] private TabPageController m_TabController;

    private TamaData m_Data;

    public override void OnPopupInit() { }

    public void SetData(TamaData _data)
    {
        m_Data = _data;

        // TabPageController가 관리하는 모든 페이지를 순회하며 데이터 주입 및 갱신
        if (m_TabController != null)
        {
            foreach (var info in m_TabController.TabPageInfos)
            {
                if (info.PageObject == null) continue;

                // 1. 스탯 페이지
                if (info.PageObject is TamaStatPage statPage) statPage.SetData(m_Data);
                // 2. 상세 정보 페이지
                else if (info.PageObject is TamaDetailPage detailPage) detailPage.SetData(m_Data);
                // 3. 메뉴 페이지
                else if (info.PageObject is TamaMenuPage menuPage) menuPage.SetData(m_Data);
            }
        }

        UpdateUI();
    }

    public override void UpdateUI()
    {
        if (m_Data == null) return;

        // 1. 공통 정보 갱신
        if (m_NameText != null) m_NameText.text = m_Data.Name;
        if (m_LevelText != null) m_LevelText.text = $"Lv.{m_Data.Level}";
        
        var pType = m_Data.Tendency.GetPersonalityType();
        if (m_TCodeText != null) m_TCodeText.text = $"[ {pType.GetLocalizedName()} ]";

        // 2. 장비 영역 갱신
        UpdateEquipmentUI();
        
        // 3. 현재 열려있는 하위 페이지 강제 갱신 (이미 SetData에서 호출했을 수 있으나 확실히 함)
        if (m_TabController != null && m_TabController.CurrentPage != null)
        {
            // 각 페이지 타입별로 RefreshUI() 호출 (동일한 인터페이스를 쓰면 더 깔끔하나 현재는 명시적으로 수행)
            if (m_TabController.CurrentPage is TamaStatPage statPage) statPage.RefreshUI();
            else if (m_TabController.CurrentPage is TamaDetailPage detailPage) detailPage.RefreshUI();
        }
    }

    private void UpdateEquipmentUI()
    {
        if (m_EquipSlots == null) return;
        // TODO: 장착 데이터 바인딩 로직 구현 예정
    }
}
