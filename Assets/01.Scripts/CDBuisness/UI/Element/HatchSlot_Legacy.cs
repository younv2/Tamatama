/*

using CD.Core;
using CD.Core.UGUI;
using UnityEngine;
using UnityEngine.UI;

public class HatchSlot_Legacy : BaseSlot, IPoolable
{

    private HatchEggData m_EggData;
    private int m_NestIdx;
    private int m_EggIdx;

    [SerializeField] private Image AddImage;
    [SerializeField] private Image LockedImage;
    [SerializeField] private Image FinishImage;
    
    public void SetData(HatchEggData _data, int _nestIdx, int _eggIdx)
    {
        m_EggData = _data;
        m_NestIdx = _nestIdx;
        m_EggIdx = _eggIdx;
        
        SetClickEvent(); 
        Init();
    }

    public override void OnInit()
    {
    }

    public override void UpdateUI()
    {
        AddImage.gameObject.SetActive(false);
        LockedImage.gameObject.SetActive(false);
        if (FinishImage != null) FinishImage.gameObject.SetActive(false);

        switch (m_EggData.State)
        {
            case HatchState.Empty:
                AddImage.gameObject.SetActive(true);
                break;
            case HatchState.Locked:
                LockedImage.gameObject.SetActive(true);
                break;
            case HatchState.Hatching:
                break;
            case HatchState.EndHatch:
                if (FinishImage != null) FinishImage.gameObject.SetActive(true);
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
                break;
            case HatchState.Locked:
                UIManager.Instance.ShowToastMessage($"{LocalizingManager.Instance.GetText("HatchStationPopup", "NeedUpgradeHatchStation")}");
                break;
            case HatchState.Hatching:
                var popup = UIManager.Instance.ShowPopup<HatchDetailPopup>(CanvasType.HUD_Overlay);
                if (popup != null)
                {
                    popup.SetHatchData(m_NestIdx, m_EggIdx);
                }
                break;
            case HatchState.EndHatch:
                HatchSystem.Instance.ClaimHatchResult(m_NestIdx, m_EggIdx);
                UIManager.Instance.ShowToastMessage("?덈줈???留덇? ?꾩깮?덉뒿?덈떎!");
                break;
            default:
                break;
        }
    }

    private void OnLongClick(BaseSlot _slot)
    {
        if (m_EggData.State != HatchState.Hatching)
            return;

        CDLogger.Log("?댁묶以??곸꽭 ?띿꽦 蹂댁뿬二쇨린", CDLogType.UI);
    }

    public void OnRelease()
    {
        m_EggData = null;
        ClearSlot();
    }
}


*/
