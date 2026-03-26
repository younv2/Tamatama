using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using CD.Core;
using CD.Core.UIToolkit;
using Cysharp.Threading.Tasks;

public class InventoryPopup : BasePopup
{
    [SerializeField] private VisualTreeAsset m_ItemTemplate;

    private ScrollView m_ScrollView;

    protected override void Awake()
    {
        base.Awake();
        m_ScrollView = m_Root.Q<ScrollView>("inventory-scroll");
    }

    protected override void OnShow()
    {
        RefreshListAsync().Forget();
    }

    private async UniTaskVoid RefreshListAsync()
    {
        await UniTask.WaitUntil(() => DataManager.Instance != null && DataManager.Instance.IsInit);

        m_ScrollView.Clear();

        var inventory = DataManager.Instance.PlayerData.InventoryData.ItemDatas;
        foreach (var typeList in inventory.Values)
        {
            foreach (var itemData in typeList)
            {
                if (itemData.Count <= 0) continue;

                var itemRoot = m_ItemTemplate.Instantiate();
                var slot = itemRoot.Q<VisualElement>(null, "item-slot");

                slot.Q<Label>("label-count").text = itemData.Count > 1 ? itemData.Count.ToString() : "";

                slot.RegisterCallback<ClickEvent>(evt => OnClickItem(itemData));

                m_ScrollView.Add(itemRoot);
            }
        }
    }

    private void OnClickItem(BaseInventoryItemData _data)
    {
        // uGUI 상세 팝업 호출 (네임스페이스 명시)
        var detailPopup = CD.Core.UIToolkit.UIManager.Instance.ShowPopup<ItemDetailPopup>(CanvasType.HUD_Overlay);
        if (detailPopup != null)
        {
            // detailPopup.SetItemData(_data); // 팝업이 주석 처리되어 있으므로 실행 안 함
        }
    }

    protected override void OnHide() { }
}
