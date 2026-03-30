using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using CD.Core;
using CD.Core.UIToolkit;
using Cysharp.Threading.Tasks;

namespace CD.Buisness.UI.Popup
{
    public class HatchStationPopup_UIT : BasePopup_UIT
    {
        [SerializeField] private VisualTreeAsset m_SlotTemplate;

        private ScrollView m_ScrollView;
        private List<VisualElement> m_ActiveSlots = new();

        protected override void Awake()
        {
            base.Awake();
            m_ScrollView = m_Root.Q<ScrollView>("hatch-scroll");
        }

        protected override void OnShow()
        {
            RefreshNestsAsync().Forget();
            // 1초마다 갱신 타이머 시작
            m_Root.schedule.Execute(UpdateTimers).Every(1000);
        }

        private async UniTaskVoid RefreshNestsAsync()
        {
            await UniTask.WaitUntil(() => DataManager.Instance != null && DataManager.Instance.IsInit);

            m_ScrollView.Clear();
            m_ActiveSlots.Clear();

            var nests = DataManager.Instance.PlayerData.HatchData.Nests;
            for (int i = 0; i < nests.Count; i++)
            {
                var nestRoot = new VisualElement { name = $"nest-{i}" };
                nestRoot.AddToClassList("hatch-nest");

                foreach (var egg in nests[i].Eggs)
                {
                    var slot = m_SlotTemplate.Instantiate();
                    slot.name = "egg-slot";
                    
                    // 데이터 바인딩 로직 (상태에 따라 표시 분기)
                    UpdateSlotUI(slot, egg);

                    nestRoot.Add(slot);
                    m_ActiveSlots.Add(slot);
                }
                m_ScrollView.Add(nestRoot);
            }
        }

        private void UpdateTimers()
        {
            // 실시간 시간 및 게이지 업데이트 로직
            var nests = DataManager.Instance.PlayerData.HatchData.Nests;
            int slotIdx = 0;
            foreach (var nest in nests)
            {
                foreach (var egg in nest.Eggs)
                {
                    if (slotIdx < m_ActiveSlots.Count)
                    {
                        UpdateSlotUI(m_ActiveSlots[slotIdx], egg);
                    }
                    slotIdx++;
                }
            }
        }

        private void UpdateSlotUI(VisualElement _slot, HatchEggData _data)
        {
            var stateLabel = _slot.Q<Label>("label-state");
            var progressFill = _slot.Q<VisualElement>("progress-fill");
            var timeLabel = _slot.Q<Label>("label-time");

            stateLabel.text = _data.State.ToString();

            if (_data.State == HatchState.Hatching)
            {
                var remain = _data.EndTime - TimeManager.Instance.GetRealTime();
                double total = _data.TotalHatchTime;
                float ratio = 1f - (float)(remain.TotalSeconds / total);
                
                progressFill.style.width = Length.Percent(Mathf.Clamp(ratio * 100f, 0, 100));
                timeLabel.text = $"{(int)remain.TotalMinutes:D2}:{(int)remain.Seconds:D2}";
            }
            else
            {
                progressFill.style.width = Length.Percent(_data.State == HatchState.EndHatch ? 100 : 0);
                timeLabel.text = _data.State == HatchState.EndHatch ? "완료!" : "--:--";
            }
        }

        protected override void OnHide() { }
    }
}
