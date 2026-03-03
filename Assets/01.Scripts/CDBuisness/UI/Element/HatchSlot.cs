
using CD.Core;
using UnityEngine;

public class HatchSlot : BaseSlot
{
    public enum State
    {
        Empty,
        Hatching,
        End
    }
    private State m_State;
    public State HatchState => m_State;

    public override void Show()
    {
        base.Show();
        UpdateUI();
    }

    protected override void UpdateUI()
    {
    }

    public override void OnInit()
    {
        m_State = State.Empty;
        SetClickEvent();
    }
    private void SetClickEvent()
    {
        SetOnClickCallback((_) => CDLogger.Log("test"));
        SetOnLongClickCallback((_) => CDLogger.Log("longtest"));
    }
}

