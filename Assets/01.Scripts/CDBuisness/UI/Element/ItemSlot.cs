using CD.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlot : BaseSlot
{
    [Header("[UI Components]")]
    [SerializeField] private Image m_ItemIcon;
    [SerializeField] private TextMeshProUGUI m_CountText;
    [SerializeField] private BaseButton m_SlotButton;

    private BaseInventoryItemData m_ItemData;

    public override void OnInit()
    {
        
    }
    private void SetClickEvent()
    {
        SetOnClickCallback(OnClick);
        SetOnLongClickCallback(OnLongClick);
    }

    private void OnClick(BaseSlot _slot)
    {
        
    }

    private void OnLongClick(BaseSlot _slot)
    {
        if (m_ItemData == null)
            return;

        CDLogger.Log("아이템 상세 속성 보여주기", CDLogType.UI);
    }

    public void OnRelease()
    {
        m_ItemData = null;
        ClearSlot();
    }
}

