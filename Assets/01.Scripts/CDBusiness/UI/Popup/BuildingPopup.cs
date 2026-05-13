using CD.Core;
using UnityEngine;
using System.Linq;

public class BuildingPopup : BasePopup
{
    [SerializeField] private BuildingSlot m_BuildingSlotPrefab;
    [SerializeField] private Transform m_BuildingSlotContainer;

    private SimpleObjectPool<BuildingSlot> m_BuildingSlotPool = new();

    public override void OnPopupInit()
    {
        m_BuildingSlotPool.Init(m_BuildingSlotPrefab, m_BuildingSlotContainer);
        m_BuildingSlotPrefab.gameObject.SetActive(false);
    }

    public override void Show()
    {
        base.Show();
    }

    public override void UpdateUI()
    {
        m_BuildingSlotPool.ReleaseAll();

        var buildings = DataManager.Instance.GameData.BuildingSettingData.BuildingDatas;

        var displayBuildings = buildings
            .Where(b => b.Level == 1)
            .OrderBy(b => b.Id)
            .ToList();

        foreach (var data in displayBuildings)
        {
            var slot = m_BuildingSlotPool.Get();
            slot.SetData(data);
            
            slot.transform.SetAsLastSibling();
        }
    }

    public override void Hide()
    {
        m_BuildingSlotPool.ReleaseAll();
        base.Hide();
    }
}
