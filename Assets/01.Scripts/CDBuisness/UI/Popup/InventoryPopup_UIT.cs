using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using CD.Core;
using CD.Core.UIToolkit;
using CD.Core.UGUI; // 하이브리드 지원
using Cysharp.Threading.Tasks;

namespace CD.Buisness.UI.Popup
{
    public class InventoryPopup_UIT : BasePopup_UIT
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

            // 모든 타입의 아이템 합치기
            var inventory = DataManager.Instance.PlayerData.InventoryData.ItemDatas;
            foreach (var typeList in inventory.Values)
            {
                foreach (var itemData in typeList)
                {
                    if (itemData.Count <= 0) continue;

                    var itemRoot = m_ItemTemplate.Instantiate();
                    var slot = itemRoot.Q<VisualElement>(null, "item-slot");

                    // 수량 표시 (long 타입 반영)
                    slot.Q<Label>("label-count").text = itemData.Count > 1 ? itemData.Count.ToString() : "";

                    // 아이콘 설정 (Addressables 연동 필요 시 보강)
                    // var meta = ItemMetaDataUtil.GetItemMetaData(itemData.Id);

                    // 클릭 시 상세 정보 (기존 uGUI 팝업 활용)
                    slot.RegisterCallback<ClickEvent>(evt => OnClickItem(itemData));

                    m_ScrollView.Add(itemRoot);
                }
            }
        }

        private void OnClickItem(BaseInventoryItemData _data)
        {
            var detailPopup = UIManager.Instance.ShowPopup<ItemDetailPopup>(CanvasType.HUD_Overlay);
            if (detailPopup != null)
            {
                detailPopup.SetItemData(_data);
            }
        }

        protected override void OnHide() { }
    }
}
