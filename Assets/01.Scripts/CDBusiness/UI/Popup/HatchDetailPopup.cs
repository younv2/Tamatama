using CD.Core;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

public class HatchDetailPopup : BasePopup
{
    [SerializeField] private ItemSlot m_ItemSlot;

    [SerializeField] private TextUI m_ItemName;
    [SerializeField] private TextUI m_TimeText; // 추가된 시간 텍스트
    [SerializeField] private GaugeBar m_TimeBar;

    [SerializeField] private CDButton m_DestroyBtn; // 원래대로 복구
    [SerializeField] private CDButton m_InstantBtn;
    [SerializeField] private CDButton m_AdBtn;

    private BaseInventoryItemData m_ItemData;
    private HatchEggData m_HatchEggData;
    private int m_NestIdx;
    private int m_EggIdx;

    private CancellationTokenSource m_LoopCts;
    private int m_LastSecond = -1;

    public override void OnPopupInit()
    {
        if (m_ItemSlot != null)
        {
            m_ItemSlot.SetOnClickCallback(null);
            m_ItemSlot.SetOnLongClickCallback(null);
        }
        if (m_DestroyBtn != null) m_DestroyBtn.SetOnClickCallback(OnClickDestroyBtn);
        if (m_InstantBtn != null) m_InstantBtn.SetOnClickCallback(OnClickInstantBtn);
        if (m_AdBtn != null) m_AdBtn.SetOnClickCallback(OnClickAdBtn);

        m_AdBtn.SetText(LocalizingManager.Instance.GetText(LocalizationCategory.HatchDetailPopup,"AdReduce",DataManager.Instance.GameData.GlobalConfigSettingData.AdHatchReduceTime/60));
    }

    public void SetHatchData(int _nestIdx, int _eggIdx)
    {
        m_NestIdx = _nestIdx;
        m_EggIdx = _eggIdx;
        m_HatchEggData = DataManager.Instance.PlayerData.HatchData.Nests[_nestIdx].Eggs[_eggIdx];

        UpdateUI();

        // 부화 중일 때만 루프 시작
        if (m_HatchEggData != null && m_HatchEggData.State == HatchState.Hatching)
        {
            StartUpdateLoop().Forget();
        }
    }


    public override void UpdateUI()
    {
        if (m_HatchEggData == null || string.IsNullOrEmpty(m_HatchEggData.ItemId))
            return;

        // 인벤토리에 없어도 메타데이터는 가져올 수 있음
        var meta = ItemMetaDataUtil.GetItemMetaData(m_HatchEggData.ItemId);
        if (meta != null)
        {
            m_ItemSlot.SetItem(new BaseInventoryItemData { Id = meta.Id, Count = 1 }); // 시각적 표시용 임시 데이터
            m_ItemName.text = LocalizingManager.Instance.GetText(LocalizationCategory.ItemName, meta.Id);
        }
        
        RefreshTimeUI();
    }

    private async UniTaskVoid StartUpdateLoop()
    {
        m_LoopCts?.Cancel();
        m_LoopCts?.Dispose();
        m_LoopCts = new CancellationTokenSource();

        while (m_HatchEggData != null && m_HatchEggData.State == HatchState.Hatching)
        {
            RefreshTimeUI();
                
            // 0.1초 대기 (게이지는 부드럽게, 연산은 적게)
            await UniTask.Delay(100, cancellationToken: m_LoopCts.Token);
        }
    }

    private void RefreshTimeUI()
    {
        if (m_HatchEggData == null) return;

        double total = GetTotalTime();
        double left = GetLeftTime();
        int currentSecond = (int)left;

        // 게이지 업데이트 (0~1)
        float ratio = total > 0 ? (float)Mathf.Clamp01(1f - (float)(left / total)) : 1f;
        m_TimeBar.SetGaugeBar(ratio);

        // 텍스트 업데이트 (1초 단위로 바뀔 때만 갱신하여 GC 최적화)
        if (m_TimeText != null && m_LastSecond != currentSecond)
        {
            m_LastSecond = currentSecond;
            m_TimeText.text = left > 0 ? GetTimeText(left) : "00:00:00";
        }

        // 부화 완료 — 로컬 UI만 EndHatch (수령 시 Finish API)
        if (left <= 0 && m_HatchEggData.State == HatchState.Hatching)
        {
            m_HatchEggData.State = HatchState.EndHatch;
            EventBus.Publish(new HatchCompleteEvent { Type = HatchEventType.Finished, NestIdx = m_NestIdx, EggIdx = m_EggIdx });
            OnClose();
        }
    }

    public override void Hide()
    {
        m_LoopCts?.Cancel();
        m_LoopCts?.Dispose();
        m_LoopCts = null;
        base.Hide();
    }

    private string GetTimeText(double _seconds)
    {
        TimeSpan span = TimeSpan.FromSeconds(_seconds);
        return string.Format("{0:D2}:{1:D2}:{2:D2}", span.Hours, span.Minutes, span.Seconds);
    }

    private double GetTotalTime()
    {
        if (m_HatchEggData == null) return 0;
        return (m_HatchEggData.EndTime - m_HatchEggData.StartTime).TotalSeconds;
    }

    private double GetLeftTime()
    {
        if (m_HatchEggData == null) return 0;
        return (m_HatchEggData.EndTime - TimeManager.Instance.GetRealTime()).TotalSeconds;
    }
    public void OnClickDestroyBtn(CDButton _btn)
    {
        OnClickDestroyBtnAsync().Forget();
    }

    private async UniTaskVoid OnClickDestroyBtnAsync()
    {
        await HatchSystem.Instance.CancelHatchAsync(m_NestIdx, m_EggIdx);
        UIManager.Instance.ShowToastMessage($"{LocalizingManager.Instance.GetText(LocalizationCategory.ToastMessage, "EggDestroied")}");
        OnClose();
    }

    public void OnClickInstantBtn(CDButton _btn)
    {
        OnClickInstantBtnAsync().Forget();
    }

    private async UniTaskVoid OnClickInstantBtnAsync()
    {
        await HatchSystem.Instance.InstantHatchAsync(m_NestIdx, m_EggIdx);
        OnClose();
    }

    public void OnClickAdBtn(CDButton _btn)
    {
        OnClickAdBtnAsync().Forget();
    }

    private async UniTaskVoid OnClickAdBtnAsync()
    {
        await HatchSystem.Instance.ReduceHatchTimeByAdAsync(m_NestIdx, m_EggIdx);
        OnClose();
    }
}
