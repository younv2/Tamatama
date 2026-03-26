/*
// [2026-03-15] AI濡??묒꽦??
using CD.Core;
using CD.Core.UGUI;
using UnityEngine;

public class TamaPopup_Legacy : BasePopup
{
    [SerializeField] private TamaSlot m_TamaSlotPrefab;
    [SerializeField] private Transform m_TamaSlotContainer;

    private SimpleObjectPool<TamaSlot> m_TamaSlotPool = new();

    public override void OnPopupInit()
    {
        m_TamaSlotPool.Init(m_TamaSlotPrefab, m_TamaSlotContainer);

        m_TamaSlotPrefab.gameObject.SetActive(false);
    }

    public override void Show()
    {
        base.Show();
        // ?앹뾽???대┫ ?뚮쭏??紐⑸줉 媛깆떊
        UpdateUI();
    }

    public override void UpdateUI()
    {
        m_TamaSlotPool.ReleaseAll();

        var characters = DataManager.Instance.PlayerData.Characters;
        
        if (characters == null || characters.Count == 0)
        {
            CDLogger.Log("蹂댁쑀???留덇? ?놁뒿?덈떎.", CDLogType.UI);
            return;
        }

        foreach (var charData in characters)
        {
            var slot = m_TamaSlotPool.Get();
            slot.SetData(charData);
            slot.Show();
        }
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

*/
