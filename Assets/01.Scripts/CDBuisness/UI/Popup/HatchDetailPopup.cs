using UnityEngine;
using UnityEngine.UIElements;
using CD.Core;
using CD.Core.UIToolkit;

public class HatchDetailPopup : BasePopup
{
    private Label m_StateLabel;
    private Label m_TimeLabel;
    private VisualElement m_ProgressFill;
    private Button m_ClaimBtn;

    private HatchEggData m_Data;
    private int m_NestIdx;
    private int m_EggIdx;

    protected override void Awake()
    {
        base.Awake();
        m_StateLabel = m_Root.Q<Label>("label-state");
        m_TimeLabel = m_Root.Q<Label>("label-time");
        m_ProgressFill = m_Root.Q<VisualElement>("progress-fill");
        m_ClaimBtn = m_Root.Q<Button>("btn-claim");

        m_ClaimBtn.clicked += OnClickClaim;
        
        // 매 초마다 갱신 타이머 시작
        m_Root.schedule.Execute(UpdateUI).Every(1000);
    }

    public void SetData(int _nestIdx, int _eggIdx)
    {
        m_NestIdx = _nestIdx;
        m_EggIdx = _eggIdx;
        m_Data = DataManager.Instance.PlayerData.HatchData.Nests[_nestIdx].Eggs[_eggIdx];
        UpdateUI();
    }

    public override void UpdateUI()
    {
        if (m_Data == null) return;

        m_StateLabel.text = m_Data.State.ToString();
        m_ClaimBtn.SetEnabled(m_Data.State == HatchState.EndHatch);

        if (m_Data.State == HatchState.Hatching)
        {
            var remain = m_Data.EndTime - TimeManager.Instance.GetRealTime();
            m_TimeLabel.text = $"{(int)remain.TotalMinutes:D2}:{(int)remain.Seconds:D2}";
            
            float ratio = 1f - (float)(remain.TotalSeconds / m_Data.TotalHatchTime);
            m_ProgressFill.style.width = Length.Percent(Mathf.Clamp(ratio * 100f, 0, 100));
        }
        else if (m_Data.State == HatchState.EndHatch)
        {
            m_TimeLabel.text = "부화 완료!";
            m_ProgressFill.style.width = Length.Percent(100);
        }
    }

    private void OnClickClaim()
    {
        HatchSystem.Instance.ClaimHatchResult(m_NestIdx, m_EggIdx);
        Hide();
    }

    protected override void OnHide() { }
}
