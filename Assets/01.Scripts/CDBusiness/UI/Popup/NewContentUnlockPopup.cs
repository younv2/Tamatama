using CD.Core;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class NewContentUnlockPopup : BasePopup
{
    [SerializeField] private Image m_FeatureIcon;
    [SerializeField] private TextUI m_FeatureNameText;
    [SerializeField] private TextUI m_DescriptionText;
    [SerializeField] private CanvasGroup m_ContentGroup;

    [SerializeField] private CDButton m_ConfirmBtn;

    private System.Action m_OnClosed;

    public override void OnPopupInit() 
    {
        m_ConfirmBtn?.SetOnClickCallback((_) => OnClose());
    }

    public void SetData(string _featureKey, System.Action _onClosed = null)
    {
        m_OnClosed = _onClosed;

        // 로컬라이징 연동 (예: Unlock_GNB_Shop_Title)
        m_FeatureNameText.text = LocalizingManager.Instance.GetText(LocalizationCategory.Unlock, $"{_featureKey}_Title");
        m_DescriptionText.text = LocalizingManager.Instance.GetText(LocalizationCategory.Unlock, $"{_featureKey}_Desc");
    }

    public override void Show()
    {
        base.Show();
        
        // 화려한 해금 연출
        if (m_ContentGroup != null)
        {
            m_ContentGroup.alpha = 0;
            m_ContentGroup.transform.localScale = Vector3.one * 0.8f;
            m_ContentGroup.DOFade(1, 0.5f);
            m_ContentGroup.transform.DOScale(1f, 0.5f).SetEase(Ease.OutBack);
        }
    }

    public override void OnClose()
    {
        base.OnClose();
        m_OnClosed?.Invoke();
    }

    public override void UpdateUI() { }
}
