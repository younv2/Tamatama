using CD.Core;
using UnityEngine;

public class TamaPopup : BasePopup
{
    [SerializeField] private TamaSlot m_TamaSlotPrefab;
    [SerializeField] private Transform m_TamaSlotContainer;

    private SimpleObjectPool<TamaSlot> m_TamaSlotPool = new();

    public override void OnPopupInit()
    {
        m_TamaSlotPool.Init(m_TamaSlotPrefab, m_TamaSlotContainer);

        m_TamaSlotPrefab.gameObject.SetActive(false);
    }

    public override void UpdateUI()
    {

    }
    public override void OnClose()
    {
        base.OnClose();
    }

    public override void Hide()
    {
        m_TamaSlotPool.ReleaseAll();

        base.Hide();
    }
}
