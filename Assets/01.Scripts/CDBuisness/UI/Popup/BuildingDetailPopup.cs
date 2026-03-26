using UnityEngine;
using UnityEngine.UIElements;
using CD.Core;
using CD.Core.UIToolkit;

public class BuildingDetailPopup : BasePopup
{
    private Label m_NameLabel;
    private Label m_DescLabel;
    private Button m_UpgradeBtn;
    private Button m_RemoveBtn;

    private BuildingObject m_TargetBuilding;

    protected override void Awake()
    {
        base.Awake();
        m_NameLabel = m_Root.Q<Label>("label-name");
        m_DescLabel = m_Root.Q<Label>("label-desc");
        m_UpgradeBtn = m_Root.Q<Button>("btn-upgrade");
        m_RemoveBtn = m_Root.Q<Button>("btn-remove");

        m_UpgradeBtn.clicked += OnClickUpgrade;
        m_RemoveBtn.clicked += OnClickRemove;
    }

    public void SetData(BuildingObject _building)
    {
        m_TargetBuilding = _building;
        var meta = DataManager.Instance.GameData.BuildingSettingData.BuildingDataDic[_building.EntityId];
        
        m_NameLabel.text = meta.Name;
        m_DescLabel.text = meta.Desc;
    }

    private void OnClickUpgrade()
    {
        CDLogger.Log($"{m_TargetBuilding.EntityId} 업그레이드 시도", CDLogType.Gameplay);
    }

    private void OnClickRemove()
    {
        CDLogger.Log($"{m_TargetBuilding.EntityId} 회수 시도", CDLogType.Gameplay);
        // TODO: 그리드 매니저에서 제거 및 인벤토리로 환수 로직
        Hide();
    }

    protected override void OnShow() { }
    protected override void OnHide() { }
}
