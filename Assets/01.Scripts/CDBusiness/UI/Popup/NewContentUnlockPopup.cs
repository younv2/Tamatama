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

    public override void UpdateUI()
    {
        // UpdateUI는 이제 SetData 내부에서만 호출되도록 흐름 제어
    }

    public override void Show()
    {
        // [수정] 팝업 루트 애니메이션만 매우 빠르게(0.15초) 재생하고 즉시 활성화
        var rootAnim = GetComponent<DOTweenAnimation>();
        if (rootAnim != null)
        {
            rootAnim.duration = 0.15f;
            rootAnim.DORewind();
            rootAnim.DORestart();
        }

        // BasePopup.Show()를 호출하되, 자식 애니메이션 중복 실행 방지 위해 수동 제어
        base.Init();
        gameObject.SetActive(true);
        
        CDLogger.Log("[Unlock] NewContentUnlockPopup Show - Background should be visible now", CDLogType.UI);
    }

    private List<ContentUnlockSlot> m_ActiveSlots = new();
    private System.Threading.CancellationTokenSource m_AnimationCTS;

    private async UniTaskVoid PlaySequenceAnimation(System.Threading.CancellationToken _token)
    {
        m_ConfirmBtn?.gameObject.SetActive(false); // 연출 시작 시 버튼 숨김

        // 팝업 배경이 뜨는 동안 아주 잠깐 대기 (0.05초)
        await UniTask.Delay(50, cancellationToken: _token);

        CDLogger.Log($"[Unlock] Start Animation sequence. Slot count: {m_ActiveSlots.Count}", CDLogType.UI);

        // 2. 하나씩 순차적으로 등장 (0.15초 애니메이션, 0.1초 간격)
        for (int i = 0; i < m_ActiveSlots.Count; i++)
        {
            if (_token.IsCancellationRequested) return;

            // 슬롯 애니메이션 시작 (0.15초 소요)
            m_ActiveSlots[i].PlayUnlockAnimation().Forget();
            
            // 다음 슬롯까지의 대기 시간을 0.1초로 단축하여 연속적으로 쏟아지게 함
            if (i < m_ActiveSlots.Count - 1)
            {
                await UniTask.Delay(100, cancellationToken: _token); 
            }
        }

        // 모든 연출이 거의 끝날 때까지 대기
        await UniTask.Delay(200, cancellationToken: _token);

        CDLogger.Log("[Unlock] Animation sequence finished. Confirm button active.", CDLogType.UI);

        // 3. 모든 연출 종료 후 확인 버튼 표시
        if (m_ConfirmBtn != null && !_token.IsCancellationRequested)
        {
            m_ConfirmBtn.gameObject.SetActive(true);
            m_ConfirmBtn.transform.localScale = Vector3.zero;
            m_ConfirmBtn.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack);
        }
    }

    /// <summary>
    /// 여러 개의 해금 정보를 설정하고 연출을 시작합니다.
    /// </summary>
    public void SetData(List<string> _featureKeys, System.Action _onClosed = null)
    {
        m_FeatureKeys = _featureKeys;
        m_OnClosed = _onClosed;

        // 이전 애니메이션 취소
        m_AnimationCTS?.Cancel();
        m_AnimationCTS?.Dispose();
        m_AnimationCTS = new System.Threading.CancellationTokenSource();

        SetupSlotsAndPlay(m_AnimationCTS.Token);
    }

    private void SetupSlotsAndPlay(System.Threading.CancellationToken _token)
    {
        // 슬롯 생성
        m_SlotPool.ReleaseAll();
        m_ActiveSlots.Clear();

        foreach (var key in m_FeatureKeys)
        {
            var slot = m_SlotPool.Get();
            slot.SetData(key); // 여기서 로드 시작
            m_ActiveSlots.Add(slot);
        }

        // 모든 로드를 기다리지 않고 즉시 연출 시퀀스 시작
        PlaySequenceAnimation(_token).Forget();
    }

    public override void OnClose()
    {
        CDLogger.Log("[Unlock] OnClose called", CDLogType.UI);
        m_AnimationCTS?.Cancel();
        base.OnClose();
        m_OnClosed?.Invoke();
    }

    public override void Hide()
    {
        m_AnimationCTS?.Cancel();
        m_SlotPool.ReleaseAll();
        base.Hide();
    }
}
