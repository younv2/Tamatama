using CD.Core;
using UnityEngine;

public class ItemDetailPopup : BasePopup
{
    [SerializeField] private ItemSlot m_ItemSlot;

    public override void OnPopupInit()
    {
        m_ItemSlot.SetOnClickCallback(null);
        m_ItemSlot.SetOnLongClickCallback(null);
    }

    public override void UpdateUI()
    {

    }
}
