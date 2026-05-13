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

    [Header("[Interaction]")]
    [SerializeField] private CDButton m_InteractionBtn;
    [SerializeField] private TextUI m_InteractionBtnText;

    private BuildingObject m_TargetObject;

    public override void OnPopupInit() 
    {
        m_InteractionBtn?.SetOnClickCallback((_) => OnClickInteraction());
    }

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
        m_LevelText.SetTextOverride($"Lv. {data.Level}");
        
        // 2. 서비스 정보 (첫 번째 서비스 기준 혹은 리스트 요약)
        string statStr = "";
        if (setting.Services != null && setting.Services.Count > 0)
        {
            var mainService = setting.Services[0];
            foreach (var effect in mainService.Effects)
            {
                statStr += $"{effect.Key}: {effect.Value}\n";
            }
            if (setting.Services.Count > 1) statStr += $"(외 {setting.Services.Count - 1}개의 메뉴 더 있음)";
        }
        else
        {
            statStr = "제공되는 서비스가 없습니다.";
        }
        m_StatInfoText.SetTextOverride(statStr);

        // 3. 업그레이드 정보
        if (data.CanUpgrade(out var nextData))
        {
            m_UpgradeBtn.gameObject.SetActive(true);
            
            string costStr = "비용: ";
            foreach (var cost in nextData.BuildCost)
            {
                costStr += $"{cost.Key} {cost.Value} ";
            }
            m_UpgradeCostText.SetTextOverride(costStr);
            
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
            m_UpgradeCostText.SetTextOverride("최대 레벨입니다.");
        }

        // 4. 특수 상호작용 버튼 (유저 전용 UI가 있는 경우)
        UpdateInteractionButton();
    }

    private void UpdateInteractionButton()
    {
        if (m_InteractionBtn == null) return;

        string buildingId = m_TargetObject.BuildingData.Id;
        bool hasSpecialPopup = false;
        string btnTextKey = "Common_Enter";

        switch (buildingId)
        {
            case GlobalData.ID.HatchStation:
                hasSpecialPopup = true;
                btnTextKey = "BuildingInteraction_Hatch";
                break;
            // 추후 추가 가능 (예: 대장간 전용 제작 팝업 등)
        }

        m_InteractionBtn.gameObject.SetActive(hasSpecialPopup);
        if (hasSpecialPopup && m_InteractionBtnText != null)
        {
            m_InteractionBtnText.SetTextOverride(LocalizingManager.Instance.GetText(LocalizationCategory.Common, btnTextKey));
        }
    }

    private void OnClickInteraction()
    {
        string buildingId = m_TargetObject.BuildingData.Id;
        
        switch (buildingId)
        {
            case GlobalData.ID.HatchStation:
                UIManager.Instance.ShowPopup<HatchStationPopup>(CanvasType.HUD_Overlay);
                OnClose(); // 상세 팝업은 닫아줌
                break;
        }
    }
}
