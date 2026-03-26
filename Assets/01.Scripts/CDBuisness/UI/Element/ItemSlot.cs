using UnityEngine;
using UnityEngine.UIElements;
using CD.Core;

/// <summary>
/// UI Toolkit용 아이템 슬롯 컨트롤러. 
/// UXML 인스턴스를 받아 내부 요소를 제어합니다.
/// </summary>
public class ItemSlot
{
    private VisualElement m_Root;
    private VisualElement m_Icon;
    private Label m_CountLabel;
    
    private BaseInventoryItemData m_Data;

    public VisualElement Root => m_Root;

    public ItemSlot(VisualElement _root)
    {
        m_Root = _root;
        m_Icon = m_Root.Q<VisualElement>("img-icon");
        m_CountLabel = m_Root.Q<Label>("label-count");

        // 클릭 이벤트 연결
        m_Root.RegisterCallback<ClickEvent>(OnClick);
    }

    public void SetData(BaseInventoryItemData _data)
    {
        m_Data = _data;
        m_CountLabel.text = _data.Count > 1 ? _data.Count.ToString() : "";
        
        // 아이콘 로드 로직 등 추가 가능
    }

    private void OnClick(ClickEvent _evt)
    {
        if (m_Data == null) return;
        
        // 상세 팝업 열기 로직
        var detailPopup = CD.Core.UIToolkit.UIManager.Instance.ShowPopupAsync<ItemDetailPopup>(CanvasType.HUD_Overlay);
        // detailPopup.SetItemData(m_Data); 
    }
}
