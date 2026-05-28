// [2026-03-15] AI로 작성됨

using CD.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
public class HatchSlot : BaseSlot, IPoolable
{

    private HatchEggData m_EggData;
    private int m_NestIdx;
    private int m_EggIdx;

    [SerializeField] private Image m_AddImage;
    [SerializeField] private Image m_LockedImage;
    [SerializeField] private Image m_FinishImage;
    
    public void SetData(HatchEggData _data, int _nestIdx, int _eggIdx)
    {
        m_EggData = _data;
        m_NestIdx = _nestIdx;
        m_EggIdx = _eggIdx;

        SetGuideKey($"HatchSlot_{_nestIdx}_{_eggIdx}"); // 가이드 타겟 키 설정
        SetClickEvent();
        Init();
    }
    public override void OnInit()
    {
    }

    public override void UpdateUI()
    {
        m_AddImage.gameObject.SetActive(false);
        m_LockedImage.gameObject.SetActive(false);
        if (m_FinishImage != null) m_FinishImage.gameObject.SetActive(false);

        switch (m_EggData.State)
        {
            case HatchState.Empty:
                m_AddImage.gameObject.SetActive(true);
                break;
            case HatchState.Locked:
                m_LockedImage.gameObject.SetActive(true);
                break;
            case HatchState.Hatching:
                break;
            case HatchState.EndHatch:
                if (m_FinishImage != null) m_FinishImage.gameObject.SetActive(true);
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
                UIManager.Instance.ShowToastMessage($"{LocalizingManager.Instance.GetText(LocalizationCategory.ToastMessage, "NeedUpgradeHatchStation")}");
                break;
            case HatchState.Hatching:
                var popup = UIManager.Instance.ShowPopup<HatchDetailPopup>(CanvasType.HUD_Overlay);
                if (popup != null)
                {
                    popup.SetHatchData(m_NestIdx, m_EggIdx);
                }
                break;
            case HatchState.EndHatch:
                OnClaimHatchAsync().Forget();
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

    private async UniTaskVoid OnClaimHatchAsync()
    {
        await HatchSystem.Instance.ClaimHatchResultAsync(m_NestIdx, m_EggIdx);
        UIManager.Instance.ShowToastMessage("새로운 타마가 탄생했습니다!");
    }

    public void OnRelease()
    {
        m_EggData = null;
        ClearSlot();
    }
}
