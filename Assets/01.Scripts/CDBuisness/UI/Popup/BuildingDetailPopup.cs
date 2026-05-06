using CD.Core;
using UnityEngine;
using UnityEngine.UI;

public class BuildingDetailPopup : BasePopup
{
    [Header("[UI Components]")]
    [SerializeField] private Image m_Icon;
    [SerializeField] private TextUI m_LevelText;
    [SerializeField] private TextUI m_StatInfoText;
    [SerializeField] private CDButton m_UpgradeBtn;
    [SerializeField] private TextUI m_UpgradeCostText;

    private BuildingObject m_TargetObject;

    public void SetData(BuildingObject _obj)
    {
        m_TargetObject = _obj;
        UpdateUI();
    }

    public override void UpdateUI()
    {
        if (m_TargetObject == null) return;

        var data = m_TargetObject.BuildingData;
        var setting = data.SettingData;

        // 1. 기본 정보
        m_LevelText.text = $"Lv. {data.Level}";
        
        // 2. 스탯 정보 (로컬라이징 키 활용 가능)
        string statStr = "";
        foreach (var effect in setting.InteractionEffects)
        {
            statStr += $"{effect.Key}: {effect.Value}\n";
        }
        m_StatInfoText.text = statStr;

        // 3. 업그레이드 정보
        if (data.CanUpgrade(out var nextData))
        {
            m_UpgradeBtn.gameObject.SetActive(true);
            
            string costStr = "비용: ";
            foreach (var cost in nextData.BuildCost)
            {
                costStr += $"{cost.Key} {cost.Value} ";
            }
            m_UpgradeCostText.text = costStr;
            
            m_UpgradeBtn.SetOnClickCallback((_) => {
                if (data.TryUpgrade())
                {
                    m_TargetObject.RefreshVisual().Forget();
                    UpdateUI();
                    
                    // 성취감 연출 (말풍선 등)
                    UIManager.Instance.ShowToastMessage("건물 업그레이드 완료!");
                }
            });
        }
        else
        {
            m_UpgradeBtn.gameObject.SetActive(false);
            m_UpgradeCostText.text = "최대 레벨입니다.";
        }
    }

    public override void OnPopupInit() { }
}
