
using CD.Core;
public enum HatchState
{
    Empty,
    Locked,
    Hatching,
    EndHatch
}
public class HatchSlot : BaseSlot, IPoolable
{

    private HatchEggData m_EggData;
    
    public override void OnInit()
    {
        SetClickEvent();
    }
    public void SetData(HatchEggData _data)
    {
        m_EggData = _data;
        Init();
    }

    public override void UpdateUI()
    {
        switch(m_EggData.State)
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

    
    private void SetClickEvent()
    {
        SetOnClickCallback(OnClick);
        SetOnLongClickCallback(OnLongClick);
    }

    private void OnClick(BaseSlot _slot)
    {
        switch (m_EggData.State)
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
        if (m_EggData.State != HatchState.Hatching)
            return;

        CDLogger.Log("해칭중 상세 속성 보여주기", CDLogType.UI);
    }

    public void OnRelease()
    {
        m_EggData = null;
        ClearSlot();
    }
}

