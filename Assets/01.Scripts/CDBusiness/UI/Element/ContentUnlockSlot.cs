using CD.Core;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Cysharp.Threading.Tasks;

public class ContentUnlockSlot : BaseUI
{
    [SerializeField] private Image m_Icon;
    [SerializeField] private TextUI m_NameText;
    [SerializeField] private TextUI m_DescriptionText;
    [SerializeField] private CanvasGroup m_CanvasGroup;

    public override void OnInit()
    {
        if (m_CanvasGroup != null) m_CanvasGroup.alpha = 0;
    }

    public void SetData(string _featureKey)
    {
        // 로컬라이징 연동 (예: Unlock_GNB_Shop_Title)
        if (m_NameText != null)
            m_NameText.SetTextOverride(LocalizingManager.Instance.GetText(LocalizationCategory.Unlock, $"{_featureKey}_Title"));

        if (m_DescriptionText != null)
            m_DescriptionText.SetTextOverride(LocalizingManager.Instance.GetText(LocalizationCategory.Unlock, $"{_featureKey}_Desc"));

        // 아이콘은 규칙에 따라 로드 (예: Icons/Unlock/{featureKey})
        LoadIcon(_featureKey);
    }

    private async void LoadIcon(string _key)
    {
        if (m_Icon == null) return;
        // 임시로 투명하게 시작하거나 기본 아이콘 설정
        var sprite = await ResourcesSystem.Instance.LoadResourceAsync<Sprite>($"Icons/Unlock/{_key}");
        if (sprite != null) m_Icon.sprite = sprite;
    }

    public async UniTask PlayUnlockAnimation()
    {
        if (m_CanvasGroup == null) return;

        m_CanvasGroup.alpha = 0;
        transform.localScale = Vector3.one * 0.5f;

        var seq = DOTween.Sequence();
        seq.Append(m_CanvasGroup.DOFade(1, 0.5f));
        seq.Join(transform.DOScale(1f, 0.5f).SetEase(Ease.OutBack));

        // [수정] UniTask 확장 메서드 대신 DOTween 자체 비동기 메서드 사용
        await seq.AsyncWaitForCompletion();
    }

    public override void UpdateUI() { }
}
