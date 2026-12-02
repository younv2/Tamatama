using CD.Core;
using UnityEngine;

public class DungeonListPopup : BasePopup
{
    [SerializeField] private DungeonSlot m_DungeonSlotPrefab;
    [SerializeField] private Transform m_DungeonSlotContainer;

    private SimpleObjectPool<DungeonSlot> m_DungeonSlotPool = new();

    public override void OnPopupInit()
    {
        m_DungeonSlotPool.Init(m_DungeonSlotPrefab, m_DungeonSlotContainer);

        m_DungeonSlotPrefab.gameObject.SetActive(false);
    }

    public override void Show()
    {
        base.Show();
        // 팝업이 열릴 때마다 목록 갱신을 위해 base.Show() -> Init() -> UpdateUI()가 수행됨
    }

    public override void UpdateUI()
    {
        m_DungeonSlotPool.ReleaseAll();

        var dungeons = DungeonManager.Instance.GetAllDungeons();
        foreach (var data in dungeons)
        {
            var slot = m_DungeonSlotPool.Get();
            slot.SetData(data);
        }
    }
    
    public override void OnClose()
    {
        base.OnClose();
    }

    public override void Hide()
    {
        m_DungeonSlotPool.ReleaseAll();
        base.Hide();
    }
}
