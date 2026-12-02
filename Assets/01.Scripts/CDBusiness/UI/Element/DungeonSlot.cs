using CD.Core;
using UnityEngine;
using UnityEngine.UI;

public class DungeonSlot : BaseSlot
{
    [Header("[UI Components]")]
    [SerializeField] private Image m_DungeonIcon;
    [SerializeField] private TextUI m_NameText; 
    [SerializeField] private TextUI m_RoomCountText; 

    private DungeonSettingDataElement m_DungeonData;

    public override void OnInit()
    {
    }
    public void SetData(DungeonSettingDataElement _data)
    {
        m_DungeonData = _data;
        SetClickEvent();
        Init();
    }

    public override void UpdateUI()
    {
        if (m_DungeonData == null) return;

        // Id를 기반으로 로컬라이징된 이름 가져오기
        if (m_NameText != null) m_NameText.SetTextOverride(LocalizingManager.Instance.GetText(LocalizationCategory.DungeonName,m_DungeonData.Id));
        
        if (m_RoomCountText != null) m_RoomCountText.SetTextOverride($"{m_DungeonData.RoomCount} Rooms");
    }

    private void SetClickEvent()
    {
        SetOnClickCallback(OnClick);
    }

    private void OnClick(BaseSlot _slot)
    {
        if (m_DungeonData == null) return;
        
        // 상세 팝업 띄우기
        var detailPopup = UIManager.Instance.ShowPopup<DungeonDetailPopup>(CanvasType.HUD_Overlay);
        if (detailPopup != null)
        {
            detailPopup.SetData(m_DungeonData);
        }
    }

    public void OnRelease()
    {
        m_DungeonData = null;
        ClearSlot();
    }

    
}
