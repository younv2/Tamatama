using System.Collections.Generic;
using UnityEngine;
using CD.Core;
using DG.Tweening;
using Cysharp.Threading.Tasks;
using System;

public class RewardPopup : BasePopup
{
    [Header("[UI Components]")]
    [SerializeField] private ItemSlot m_ItemSlotPrefab;
    [SerializeField] private Transform m_ItemSlotContainer;
    [SerializeField] private CDButton m_ConfirmBtn;

    private SimpleObjectPool<ItemSlot> m_ItemPool = new();
    private Action m_OnClosed;

    public override void OnPopupInit()
    {
        m_ItemPool.Init(m_ItemSlotPrefab, m_ItemSlotContainer);
        m_ItemSlotPrefab.gameObject.SetActive(false);
        
        m_ConfirmBtn.SetOnClickCallback((_) => OnClose());
    }

    public override void Show()
    {
        base.Show();
        // 초기에는 확인 버튼 비활성화 (연출 후 활성화 선택 사항)
        // m_ConfirmBtn.gameObject.SetActive(false);
    }

    /// <summary>
    /// 보상 목록을 설정하고 순차적 등장 연출을 시작합니다.
    /// </summary>
    public async UniTask SetData(Dictionary<string, long> _rewards, Action _onClosed = null)
    {
        m_OnClosed = _onClosed;
        m_ItemPool.ReleaseAll();

        if (_rewards == null || _rewards.Count == 0) return;

        // 1. 슬롯들 미리 생성하여 스케일 0으로 숨겨두기
        List<ItemSlot> slots = new List<ItemSlot>();
        foreach (var reward in _rewards)
        {
            var slot = m_ItemPool.Get();
            slot.SetItem(new BaseInventoryItemData { Id = reward.Key, Count = reward.Value });
            slot.transform.localScale = Vector3.zero;
            slot.Show();
            slots.Add(slot);
        }

        // 2. 0.1초 간격으로 순차 등장
        foreach (var slot in slots)
        {
            slot.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack);
            await UniTask.Delay(100); // 0.1초 대기
        }

        // 모든 연출이 끝나면 확인 버튼 활성화 (필요 시)
        // m_ConfirmBtn.gameObject.SetActive(true);
    }

    public override void OnClose()
    {
        base.OnClose();
        m_OnClosed?.Invoke();
    }

    public override void UpdateUI() { }
}
