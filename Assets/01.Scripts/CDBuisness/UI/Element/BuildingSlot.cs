using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CD.Core;
using CD.Core.UGUI;

/// <summary>
/// 건설 팝업 리스트의 개별 항목을 담당하는 슬롯. BaseSlot을 상속받아 클릭 이벤트를 관리합니다.
/// </summary>
public class BuildingSlot : BaseSlot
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
        Init(); // BaseSlot의 초기화 호출
    }

    public override void OnInit()
    {
        // 필요한 초기화 로직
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

        // 1. 배치 모드 시작
        PlacementManager.Instance.StartPlacement(m_Data.Id, m_Data.GetSize());
        
        // 2. 팝업 닫기
        UIManager.Instance.ClosePopup<BuildingPopup>();
        
        CDLogger.Log($"{m_Data.Name} 배치 모드 전환", CDLogType.UI);
    }
}
