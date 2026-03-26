/*
using CD.Core;
using CD.Core.UGUI;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

public class HatchDetailPopup_Legacy : BasePopup
{
    [SerializeField] private ItemSlot m_ItemSlot;

    [SerializeField] private TextUI m_ItemName;
    [SerializeField] private TextUI m_TimeText; // 異붽????쒓컙 ?띿뒪??
    [SerializeField] private GaugeBar m_TimeBar;

    [SerializeField] private CDButton m_HatchingBtn;
    [SerializeField] private CDButton m_InstantBtn;
    [SerializeField] private CDButton m_AdBtn;

    private BaseInventoryItemData m_ItemData;
    private HatchEggData m_HatchEggData;

    private CancellationTokenSource m_LoopCts;
    private int m_LastSecond = -1;

    public override void OnPopupInit()
    {
        if (m_ItemSlot != null)
        {
            m_ItemSlot.SetOnClickCallback(null);
            m_ItemSlot.SetOnLongClickCallback(null);
        }

        if (m_HatchingBtn != null) m_HatchingBtn.SetOnClickCallback(OnClickHatchingBtn);
        if (m_InstantBtn != null) m_InstantBtn.SetOnClickCallback(OnClickInstantBtn);
        if (m_AdBtn != null) m_AdBtn.SetOnClickCallback(OnClickAdBtn);
    }

    public void SetHatchData(int _nestIdx, int _eggIdx)
    {
        m_HatchEggData = DataManager.Instance.PlayerData.HatchData.Nests[_nestIdx].Eggs[_eggIdx];
        
        m_ItemData = null;
        if (!string.IsNullOrEmpty(m_HatchEggData.ItemId))
        {
            m_ItemData = PlayerInventoryUtil.GetItemDataById(m_HatchEggData.ItemId);
        }
        
        UpdateUI();

        // 遺??以묒씪 ?뚮쭔 猷⑦봽 ?쒖옉
        if (m_HatchEggData.State == HatchState.Hatching)
        {
            StartUpdateLoop().Forget();
        }
    }

    public override void UpdateUI()
    {
        if (m_ItemData == null)
            return;

        m_ItemSlot.SetItem(m_ItemData);
        m_ItemName.text = LocalizingManager.Instance.GetText("ItemName", m_ItemData.Id);
        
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
                
            // 0.1珥??湲?(寃뚯씠吏??遺?쒕읇寃? ?곗궛? ?곴쾶)
            await UniTask.Delay(100, cancellationToken: m_LoopCts.Token);
        }
    }

    private void RefreshTimeUI()
    {
        if (m_HatchEggData == null) return;

        double total = GetTotalTime();
        double left = GetLeftTime();
        int currentSecond = (int)left;

        // 寃뚯씠吏 ?낅뜲?댄듃 (0~1)
        float ratio = total > 0 ? (float)Mathf.Clamp01(1f - (float)(left / total)) : 1f;
        m_TimeBar.SetGaugeBar(ratio);

        // ?띿뒪???낅뜲?댄듃 (1珥??⑥쐞濡?諛붾??뚮쭔 媛깆떊?섏뿬 GC 理쒖쟻??
        if (m_TimeText != null && m_LastSecond != currentSecond)
        {
            m_LastSecond = currentSecond;
            m_TimeText.text = left > 0 ? GetTimeText(left) : "00:00:00";
        }

        // 遺???꾨즺 ??泥섎━
        if (left <= 0 && m_HatchEggData.State == HatchState.Hatching)
        {
            m_HatchEggData.State = HatchState.EndHatch;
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
    public void OnClickHatchingBtn(CDButton _btn)
    {
        CDLogger.Log("遺?붿떆?ㅼ옄!");

        OnClose();
    }
    public void OnClickInstantBtn(CDButton _btn)
    {
        CDLogger.Log("?ы솕 源롪퀬 利됱떆 遺?붿떆?ㅼ옄!");

        OnClose();
    }
    public void OnClickAdBtn(CDButton _btn)
    {
        CDLogger.Log("愿묎퀬 蹂댁뿬二쇨퀬 諛섏젅 ?⑥텞?쒖폒二쇱옄!(1?뚮쭔)");

        OnClose();
    }
}

*/
