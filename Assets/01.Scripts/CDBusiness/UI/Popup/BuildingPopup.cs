using CD.Core;
using UnityEngine;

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
        UpdateUI();
    }

    public override void UpdateUI()
    {
        m_BuildingSlotPool.ReleaseAll();

        // DataManager에서 모든 건물 데이터 가져오기
        var buildings = DataManager.Instance.GameData.BuildingSettingData.BuildingDatas;
        
        foreach (var data in buildings)
        {
            var slot = m_BuildingSlotPool.Get();
            slot.SetData(data);
        }
    }

    public override void Hide()
    {
        m_BuildingSlotPool.ReleaseAll();
        base.Hide();
    }
}
