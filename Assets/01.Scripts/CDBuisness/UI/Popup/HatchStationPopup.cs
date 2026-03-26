using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using CD.Core;
using CD.Core.UIToolkit;
using Cysharp.Threading.Tasks;

public class HatchStationPopup : BasePopup
{
    [SerializeField] private VisualTreeAsset m_SlotTemplate;

    private VisualElement m_NestContainer;
    private List<VisualElement> m_ActiveSlots = new();
    private bool m_IsLayoutCalculated = false;

    protected override void Awake()
    {
        base.Awake();
        m_NestContainer = m_Root.Q<VisualElement>("nest-container");
        
        // 레이아웃 크기가 결정될 때 배치를 수행하도록 이벤트 연결
        m_NestContainer.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
    }

    private void OnGeometryChanged(GeometryChangedEvent _evt)
    {
        // 컨테이너 크기가 유효하게 잡혔을 때만 배치 수행
        if (_evt.newRect.width > 50 && _evt.newRect.height > 50)
        {
            m_IsLayoutCalculated = true;
            RefreshNests();
        }
    }

    protected override void OnShow()
    {
        if (m_IsLayoutCalculated)
        {
            RefreshNests();
        }
        
        // 갱신 타이머
        m_Root.schedule.Execute(UpdateTimers).Every(1000);
    }

    private void RefreshNests()
    {
        if (DataManager.Instance == null || !DataManager.Instance.IsInit) return;

        m_NestContainer.Clear();
        m_ActiveSlots.Clear();

        // 모든 Nest의 모든 Egg들을 하나의 리스트로 모음 (n각형 배치를 위해)
        var nests = DataManager.Instance.PlayerData.HatchData.Nests;
        List<(HatchEggData data, int nestIdx, int eggIdx)> allEggs = new();

        for (int i = 0; i < nests.Count; i++)
        {
            for (int j = 0; j < nests[i].Eggs.Count; j++)
            {
                allEggs.Add((nests[i].Eggs[j], i, j));
            }
        }

        int totalCount = allEggs.Count;
        if (totalCount == 0) return;

        // 컨테이너 정중앙 좌표 및 반지름 계산
        float width = m_NestContainer.layout.width;
        float height = m_NestContainer.layout.height;
        Vector2 center = new Vector2(width / 2f, height / 2f);
        
        // 슬롯이 1개면 중앙, 여러 개면 n각형 배치
        float radius = totalCount > 1 ? Mathf.Min(width, height) * 0.35f : 0f;

        for (int i = 0; i < totalCount; i++)
        {
            // 각도 계산: 상단(12시 방향)부터 시계 방향 배치
            float angle = (i * 2 * Mathf.PI / totalCount) - (Mathf.PI / 2);
            float posX = center.x + Mathf.Cos(angle) * radius;
            float posY = center.y + Mathf.Sin(angle) * radius;

            var itemAsset = m_SlotTemplate.Instantiate();
            // TemplateContainer 내부의 실제 슬롯 루트 추출
            var slot = itemAsset.Q<VisualElement>(null, "hatch-slot");
            if (slot == null) slot = itemAsset.ElementAt(0);

            // 스타일 강제 적용 (USS 간섭 방지)
            slot.style.position = Position.Absolute;
            slot.style.left = posX;
            slot.style.top = posY;
            slot.style.width = 150; // 크기 명시적 고정
            slot.style.height = 150;
            // 중심점 보정 (슬롯의 정중앙이 posX, posY에 오도록)
            slot.style.translate = new StyleTranslate(new Translate(Length.Percent(-50), Length.Percent(-50), 0));
            
            // 데이터 바인딩
            var eggInfo = allEggs[i];
            int nestIdx = eggInfo.nestIdx;
            int eggIdx = eggInfo.eggIdx;
            
            slot.RegisterCallback<ClickEvent>((evt) => OnClickSlot(nestIdx, eggIdx));
            UpdateSlotUI(slot, eggInfo.data);

            m_NestContainer.Add(slot);
            m_ActiveSlots.Add(slot);
        }
        
        CDLogger.Log($"부화장 배치 완료: 총 {totalCount}개 슬롯", CDLogType.UI);
    }

    private void UpdateTimers()
    {
        if (DataManager.Instance == null) return;
        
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

        if (stateLabel != null) stateLabel.text = _data.State.ToString();

        if (_data.State == HatchState.Hatching)
        {
            var remain = _data.EndTime - TimeManager.Instance.GetRealTime();
            double total = _data.TotalHatchTime;
            float ratio = total > 0 ? 1f - (float)(remain.TotalSeconds / total) : 1f;
            
            if (progressFill != null) progressFill.style.width = Length.Percent(Mathf.Clamp(ratio * 100f, 0, 100));
            if (timeLabel != null) timeLabel.text = $"{(int)remain.TotalMinutes:D2}:{(int)remain.Seconds:D2}";
        }
        else
        {
            if (progressFill != null) progressFill.style.width = Length.Percent(_data.State == HatchState.EndHatch ? 100 : 0);
            if (timeLabel != null) timeLabel.text = _data.State == HatchState.EndHatch ? "완료!" : "--:--";
        }
    }

    private void OnClickSlot(int _nestIdx, int _eggIdx)
    {
        UIManager.Instance.ShowPopupAsync<HatchDetailPopup>().ContinueWith(popup => 
        {
            if (popup != null)
            {
                popup.SetData(_nestIdx, _eggIdx);
            }
        }).Forget();
    }

    protected override void OnHide() 
    {
        // 팝업이 닫힐 때 레이아웃 계산 플래그 초기화
        m_IsLayoutCalculated = false;
    }
}
