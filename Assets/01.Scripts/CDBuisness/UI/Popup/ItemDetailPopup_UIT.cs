using UnityEngine;
using UnityEngine.UIElements;
using CD.Core;
using CD.Core.UIToolkit;

namespace CD.Buisness.UI.Popup
{
    public class ItemDetailPopup_UIT : BasePopup_UIT
    {
        private Label m_NameLabel;
        private Label m_GradeLabel;
        private Label m_DescLabel;
        private Button m_UseBtn;
        
        private BaseInventoryItemData m_Data;

        protected override void Awake()
        {
            base.Awake();
            m_NameLabel = m_Root.Q<Label>("label-name");
            m_GradeLabel = m_Root.Q<Label>("label-grade");
            m_DescLabel = m_Root.Q<Label>("label-desc");
            m_UseBtn = m_Root.Q<Button>("btn-use");

            m_UseBtn.clicked += OnClickUse;
        }

        public void SetItemData(BaseInventoryItemData _data)
        {
            m_Data = _data;
            var meta = ItemMetaDataUtil.GetItemMetaData(_data.Id);
            
            if (meta != null)
            {
                m_NameLabel.text = meta.Id; // 실제 이름 데이터가 있다면 교체
                m_GradeLabel.text = meta.Grade.ToString();
                m_DescLabel.text = $"보유 수량: {_data.Count}\n아이템 설명을 여기에 표시합니다.";
                
                // 사용 가능 여부에 따른 버튼 활성화
                m_UseBtn.SetEnabled(meta.Type != ItemType.Goods);
            }
        }

        private void OnClickUse()
        {
            if (m_Data == null) return;

            var meta = ItemMetaDataUtil.GetItemMetaData(m_Data.Id);
            if (meta == null) return;

            switch (meta.Type)
            {
                case ItemType.Egg:
                    if (HatchSystem.Instance.StartHatch(m_Data.Id)) Hide();
                    break;
                case ItemType.Build:
                    PlacementManager.Instance.StartPlacement(meta.TargetId, Vector2Int.one); // 사이즈 보정 필요
                    Hide();
                    break;
            }
        }

        protected override void OnShow() { }
        protected override void OnHide() { }
    }
}
