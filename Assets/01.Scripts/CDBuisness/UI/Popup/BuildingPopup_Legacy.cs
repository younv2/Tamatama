/*
using UnityEngine;
using CD.Core;
using CD.Core.UGUI;
using System.Collections.Generic;

public class BuildingPopup_Legacy : BasePopup
{
    [SerializeField] private RectTransform m_ContentRoot;
    [SerializeField] private BuildingSlot_Legacy m_SlotPrefab;

    private List<BuildingSlot_Legacy> m_ActiveSlots = new();

    public override void OnPopupInit()
    {
        // 초기 로드 시 UI 업데이트
        UpdateUI();
    }

    public override void UpdateUI()
    {
        ClearSlots();

        // 1. 빌딩 데이터 가져오기
        var buildingData = DataManager.Instance.GameData.BuildingSettingData.BuildingDatas;

        // 2. 루프를 돌며 슬롯 생성
        foreach (var data in buildingData)
        {
            // 장식물 제외 로직이 필요하다면 여기서 필터링 가능
            // if (data.Type != BuildingType.Building) continue;

            BuildingSlot_Legacy slot = Instantiate(m_SlotPrefab, m_ContentRoot);
            slot.Init(data);
            m_ActiveSlots.Add(slot);
        }
        
        CDLogger.Log($"빌딩 목록 갱신 완료: {m_ActiveSlots.Count}개", CDLogType.UI);
    }

    private void ClearSlots()
    {
        foreach (var slot in m_ActiveSlots)
        {
            if (slot != null) Destroy(slot.gameObject);
        }
        m_ActiveSlots.Clear();
    }
}
*/
