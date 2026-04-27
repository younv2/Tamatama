using UnityEngine;
using CD.Core;
using System.Collections.Generic;
using System.Linq;

public class EggEncyclopediaPage : TabPage
{
    [SerializeField] private EggEncyclopediaSlot m_SlotPrefab;
    [SerializeField] private Transform m_SlotContainer;

    private SimpleObjectPool<EggEncyclopediaSlot> m_SlotPool = new();

    public override void OnInit()
    {
        if (m_SlotPrefab != null && m_SlotContainer != null)
        {
            m_SlotPool.Init(m_SlotPrefab, m_SlotContainer);
            m_SlotPrefab.gameObject.SetActive(false);
        }
    }

    public override void OnInit(int _prevPageIndex, int _myPageIndex)
    {
        Init();
    }

    public override void UpdateUI()
    {
        if (DataManager.Instance == null || !DataManager.Instance.IsInit) return;

        m_SlotPool.ReleaseAll();

        // 1. 모든 알 데이터 가져오기
        var eggDatas = DataManager.Instance.GameData.EggSettingData.EggDatas;
        var encyclopedia = DataManager.Instance.PlayerData.EggEncyclopedia;

        foreach (var egg in eggDatas)
        {
            var progress = encyclopedia.GetProgress(egg.Id);
            
            // [수정] 기획 반영: "한번이라도 부화시키지 않은 건 볼수가 없어"
            // 하지만 "그리드 형식으로 전체를 보여주며"를 고려해, 
            // 일단은 해금된 알들만 리스트에 추가하여 보여줍니다.
            if (!progress.IsUnlocked) continue;

            var slot = m_SlotPool.Get();
            slot.SetData(egg, progress, OnSlotClicked);
        }
    }

    private void OnSlotClicked(EggSettingDataElement _egg)
    {
        // 알 상세 페이지/팝업 열기 (기획상 나중에 추가)
        CDLogger.Log($"알 상세 보기: {_egg.Id}", CDLogType.UI);
        
        // TODO: UIManager.Instance.ShowPopup<EggDetailPopup>().SetData(_egg);
    }
}
