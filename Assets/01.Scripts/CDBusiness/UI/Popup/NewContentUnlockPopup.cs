using CD.Core;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Cysharp.Threading.Tasks;

public class NewContentUnlockPopup : BasePopup
{
    [Header("[UI Components]")]
    [SerializeField] private ContentUnlockSlot m_SlotPrefab;
    [SerializeField] private Transform m_SlotContainer; // HorizontalLayoutGroup이 붙어있어야 함
    [SerializeField] private CDButton m_ConfirmBtn;

    private SimpleObjectPool<ContentUnlockSlot> m_SlotPool = new();
    private List<string> m_FeatureKeys = new();
    private System.Action m_OnClosed;

    public override void OnPopupInit()
    {
        m_SlotPool.Init(m_SlotPrefab, m_SlotContainer);
        m_SlotPrefab.gameObject.SetActive(false);
        m_ConfirmBtn?.SetOnClickCallback((_) => OnClose());
    }

    /// <summary>
    /// 여러 개의 해금 정보를 설정합니다.
    /// </summary>
    public void SetData(List<string> _featureKeys, System.Action _onClosed = null)
    {
        m_FeatureKeys = _featureKeys;
        m_OnClosed = _onClosed;

        UpdateUI();
    }

    public override void UpdateUI()
    {
        m_SlotPool.ReleaseAll();
        m_ConfirmBtn?.gameObject.SetActive(false); // 연출 중에는 버튼 숨김

        foreach (var key in m_FeatureKeys)
        {
            var slot = m_SlotPool.Get();
            slot.SetData(key);
        }
    }

    public override void Show()
    {
        base.Show();
        PlaySequenceAnimation().Forget();
    }

    private async UniTaskVoid PlaySequenceAnimation()
    {
        // 1. 모든 슬롯을 일단 숨김 상태로 시작 (UpdateUI에서 Get 할 때 이미 숨겨져 있음)
        var activeSlots = m_SlotContainer.GetComponentsInChildren<ContentUnlockSlot>();

        // 2. 하나씩 순차적으로 등장 (1초 간격)
        for (int i = 0; i < activeSlots.Length; i++)
        {
            await activeSlots[i].PlayUnlockAnimation();
            
            // 마지막 항목이 아니면 대기
            if (i < activeSlots.Length - 1)
            {
                await UniTask.Delay(1000); // 1초 연출 대기
            }
        }

        // 3. 모든 연출 종료 후 확인 버튼 표시
        if (m_ConfirmBtn != null)
        {
            m_ConfirmBtn.gameObject.SetActive(true);
            m_ConfirmBtn.transform.localScale = Vector3.zero;
            m_ConfirmBtn.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack);
        }
    }

    public override void OnClose()
    {
        base.OnClose();
        m_OnClosed?.Invoke();
    }

    public override void Hide()
    {
        m_SlotPool.ReleaseAll();
        base.Hide();
    }
}
