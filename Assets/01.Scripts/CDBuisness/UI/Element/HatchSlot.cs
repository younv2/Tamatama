
using CD.Core;
using UnityEngine;
using UnityEngine.UI;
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

    [SerializeField] private Image AddImage;
    
    public override void OnInit()
    {
        SetClickEvent();
        if (InventoryUtil.AddItemInInventory("Egg_Normal_Human_1", 11) > 0)
            CDLogger.Log("맥스 초과요~");
        if (InventoryUtil.AddItemInInventory("Egg_Normal_Devil_1", 11) > 0)
            CDLogger.Log("맥스 초과요~");
    }
    public void SetData(HatchEggData _data)
    {
        m_EggData = _data;
        Init();
    }

    public override void UpdateUI()
    {
        AddImage.gameObject.SetActive(false);
        switch (m_EggData.State)
        {
            case HatchState.Empty:
                AddImage.gameObject.SetActive(true);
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
                CDLogger.Log(DataManager.Instance.PlayerData.InventoryData.ItemDatas[ItemType.Egg][0].Id + " " + DataManager.Instance.PlayerData.InventoryData.ItemDatas[ItemType.Egg][0].Count, CDLogType.UI);
                break;
            case HatchState.Locked:
                UIManager.Instance.ShowToastMessage($"{LocalizingManager.Instance.GetText("HatchStationPopup", "NeedUpgradeHatchStation")}");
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

