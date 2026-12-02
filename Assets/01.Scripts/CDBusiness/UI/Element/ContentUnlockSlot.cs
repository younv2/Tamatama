using CD.Core;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Cysharp.Threading.Tasks;

public class ContentUnlockSlot : BaseUI
{
    [SerializeField] private Image m_Icon;
    [SerializeField] private TextUI m_NameText;
    [SerializeField] private CanvasGroup m_CanvasGroup;

    public override void OnInit()
    {
        if (m_CanvasGroup != null) m_CanvasGroup.alpha = 0;
    }

    private UniTaskVoid m_IconLoadTask;

    public void SetData(string _featureKey)
    {
        // 로컬라이징 연동 (예: Unlock_GNB_Shop_Title)
        if (m_NameText != null)
            m_NameText.SetTextOverride(LocalizingManager.Instance.GetText(LocalizationCategory.Unlock, $"{_featureKey}_Title"));

        // 아이콘 로드 시작 (기다리지 않음)
        m_IconLoadTask = LoadIcon(_featureKey);
    }

    private async UniTaskVoid LoadIcon(string _key)
    {
        if (m_Icon == null) return;
        var sprite = await ResourcesSystem.Instance.LoadResourceAsync<Sprite>($"Icons/Unlock/{_key}");
        if (sprite != null) m_Icon.sprite = sprite;
    }

    public async UniTask PlayUnlockAnimation()
    {
        if (m_CanvasGroup == null) return;

        // [수정] 아이콘 로드 완료를 기다리지 않고 즉시 연출 시작 (반응성 최우선)
        m_CanvasGroup.alpha = 0;
        transform.localScale = Vector3.one * 0.5f;

        var seq = DOTween.Sequence();
        seq.Append(m_CanvasGroup.DOFade(1, 0.15f)); // 0.15초로 더 단축
        seq.Join(transform.DOScale(1f, 0.15f).SetEase(Ease.OutBack));

        await seq.AsyncWaitForCompletion();
    }

    public override void UpdateUI() { }
}
