using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using CD.Core;
using CD.Core.UIToolkit;
using Cysharp.Threading.Tasks;

namespace CD.Buisness.UI.Popup
{
    public class ShopPopup_UIT : BasePopup_UIT
    {
        [SerializeField] private VisualTreeAsset m_ItemTemplate;

        private ScrollView m_ScrollView;

        protected override void Awake()
        {
            base.Awake();
            m_ScrollView = m_Root.Q<ScrollView>("shop-scroll");
        }

        protected override void OnShow()
        {
            RefreshListAsync().Forget();
        }

        private async UniTaskVoid RefreshListAsync()
        {
            await UniTask.WaitUntil(() => DataManager.Instance != null && DataManager.Instance.IsInit);

            m_ScrollView.Clear();

            // 모든 빌딩과 알 아이템을 상점에 표시 (간단한 예시)
            var buildingItems = DataManager.Instance.GameData.BuildingSettingData.BuildingDatas;
            
            foreach (var data in buildingItems)
            {
                var itemRoot = m_ItemTemplate.Instantiate();
                
                itemRoot.Q<Label>("label-name").text = data.Name;
                itemRoot.Q<Label>("label-desc").text = data.Desc;
                
                // 첫 번째 코스트 표시
                if (data.Costs.Count > 0)
                    itemRoot.Q<Label>("label-price").text = data.Costs[0].ToString();

                var buyBtn = itemRoot.Q<Button>("btn-build"); // ShopItem.uxml의 클래스 재사용
                if (buyBtn != null)
                {
                    buyBtn.text = "구매";
                    buyBtn.clicked += () => OnClickBuy(data);
                }

                m_ScrollView.Add(itemRoot);
            }
        }

        private void OnClickBuy(BuildingSettingDataElement _data)
        {
            // TODO: 재화 체크 및 아이템 지급 로직
            CDLogger.Log($"{_data.Name} 구매 시도", CDLogType.Gameplay);
        }

        protected override void OnHide() { }
    }
}
