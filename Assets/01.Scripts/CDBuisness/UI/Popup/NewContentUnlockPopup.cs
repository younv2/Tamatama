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

    public override void OnPopupInit() { }

    public void SetData(string _featureKey)
    {
        // 로컬라이징 연동 (예: Unlock_Feature_Hatch_Title)
        m_FeatureNameText.text = LocalizingManager.Instance.GetText("Unlock", $"{_featureKey}_Title");
        m_DescriptionText.text = LocalizingManager.Instance.GetText("Unlock", $"{_featureKey}_Desc");
        
        // 아이콘 로드 (필요 시)
        // LoadIcon(_featureKey);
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

    public override void UpdateUI() { }
}
