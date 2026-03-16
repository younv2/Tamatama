// [2026-03-15] AI로 작성됨
using CD.Core;
using UnityEngine;

public class HatchDetailPopup : BasePopup
{
    [SerializeField] private ItemSlot m_ItemSlot;

    [SerializeField] private TextUI m_ItemName;
    [SerializeField] private GaugeBar m_TimeBar;

    [SerializeField] private CDButton m_HatchingBtn;
    [SerializeField] private CDButton m_InstantBtn;
    [SerializeField] private CDButton m_AdBtn;

    private BaseInventoryItemData m_ItemData;
    private HatchData m_HatchData;
    private int m_NestIdx;
    private int m_EggIdx;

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

    public void SetItemData(BaseInventoryItemData _itemData)
    {
        m_ItemData = _itemData;
        UpdateUI();
    }

    public void SetHatchData(int _nestIdx, int _eggIdx)
    {
        m_NestIdx = _nestIdx;
        m_EggIdx = _eggIdx;

        var egg = DataManager.Instance.PlayerData.HatchData.Nests[_nestIdx].Eggs[_eggIdx];
        
        // 종족 ID가 아닌, 알 아이템 정보를 찾을 수 위한 안전한 접근
        m_ItemData = null;
        if (egg.RaceType != RaceType.None)
        {
            // 종족에 맞는 알 아이템 ID를 추정하거나 검색 (데이터 구조에 따라 보완 필요)
            string estimatedEggId = egg.RaceType.ToString().Replace("Race_", "Egg_Normal_") + "_1"; 
            m_ItemData = PlayerInventoryUtil.GetItemDataById(estimatedEggId);
        }
        
        UpdateUI();
    }

    public override void UpdateUI()
    {
        if (m_ItemData == null)
            return;
        m_ItemSlot.SetItem(m_ItemData);
        m_ItemName.text = LocalizingManager.Instance.GetText("ItemName", m_ItemData.Id);
    }
    public void OnClickHatchingBtn(CDButton _btn)
    {
        CDLogger.Log("부화시키자!");

        OnClose();
    }
    public void OnClickInstantBtn(CDButton _btn)
    {
        CDLogger.Log("재화 깎고 즉시 부화시키자!");

        OnClose();
    }
    public void OnClickAdBtn(CDButton _btn)
    {
        CDLogger.Log("광고 보여주고 반절 단축시켜주자!(1회만)");

        OnClose();
    }
}
