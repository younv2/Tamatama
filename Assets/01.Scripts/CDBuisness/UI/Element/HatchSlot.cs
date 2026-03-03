
using CD.Core;
using UnityEngine;
public enum HatchState
{
    Empty,
    Locked,
    Hatching,
    EndHatch
}
public class HatchSlot : BaseSlot
{
    
    private HatchState m_State;
    public HatchState HatchState => m_State;

    public override void Show()
    {
        base.Show();
        UpdateUI();
    }

    protected override void UpdateUI()
    {
        switch(m_State)
        {
            case HatchState.Empty:
                break;
            case HatchState.Locked:
                break;
            case HatchState.Hatching:
                break;
            case HatchState.EndHatch:
                break;
            default:
                break;
        }
    }

    public override void OnInit()
    {
        m_State = HatchState.Empty;
        SetClickEvent();
    }
    private void SetClickEvent()
    {
        SetOnClickCallback(OnClick);
        SetOnLongClickCallback(OnLongClick);
    }

    public void SetHatchState(HatchState _state)
    {
        m_State = _state;
    }

    private void OnClick(BaseSlot _slot)
    {
        switch (m_State)
        {
            case HatchState.Empty:
                CDLogger.Log("비어있으므로 알 장착할수 있도록~", CDLogType.UI);
                break;
            case HatchState.Locked:
                CDLogger.Log("잠겨있으므로 구매 팝업~", CDLogType.UI);
                break;
            case HatchState.Hatching:
                CDLogger.Log("해칭중~ 뭘띄울까", CDLogType.UI);
                break;
            case HatchState.EndHatch:
                CDLogger.Log("끝났어요~ 컷씬 보여주고 팝업~", CDLogType.UI);
                break;
            default:
                break;
        }
    }

    private void OnLongClick(BaseSlot _slot)
    {
        if (m_State != HatchState.Hatching)
            return;

        CDLogger.Log("해칭중 상세 속성 보여주기", CDLogType.UI);
    }
}

