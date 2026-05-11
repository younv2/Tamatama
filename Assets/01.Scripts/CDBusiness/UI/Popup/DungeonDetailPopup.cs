using System.Collections.Generic;
using UnityEngine;
using CD.Core;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;

public class DungeonDetailPopup : BasePopup
{
    [Header("[Dungeon Info]")]
    [SerializeField] private TextUI m_DungeonTitle;
    [SerializeField] private TextUI m_DungeonDesc;
    [SerializeField] private TextUI m_DifficultyInfo;

    [Header("[Party Selection]")]
    [SerializeField] private TamaSlot m_TamaSlotPrefab;
    [SerializeField] private Transform m_TamaSlotContainer;
    [SerializeField] private TextUI m_PartyStatusText; // "0 / 3명 선택됨"

    [Header("[Buttons]")]
    [SerializeField] private Button m_StartBtn;

    private DungeonSettingDataElement m_Data;
    private List<TamaData> m_SelectedParty = new();
    private SimpleObjectPool<TamaSlot> m_TamaSlotPool = new();

    public override void OnPopupInit()
    {
        m_TamaSlotPool.Init(m_TamaSlotPrefab, m_TamaSlotContainer);
        m_TamaSlotPrefab.gameObject.SetActive(false);

        m_StartBtn.onClick.AddListener(OnClickStart);
    }

    public void SetData(DungeonSettingDataElement _data)
    {
        m_Data = _data;
        m_SelectedParty.Clear();
        UpdateUI();
    }

    public override void UpdateUI()
    {
        if (m_Data == null) return;

        // 1. 던전 정보 갱신
        m_DungeonTitle.SetTextOverride(LocalizingManager.Instance.GetText(LocalizationCategory.DungeonName, m_Data.Id));
        if (m_DungeonDesc != null) m_DungeonDesc.SetTextOverride(LocalizingManager.Instance.GetText(LocalizationCategory.DungeonDesc, m_Data.Id));
        m_DifficultyInfo.SetTextOverride($"방 개수: {m_Data.RoomCount} | 험난함: {m_Data.EnergyCostPerRoom:F1}");

        // 2. 타마 목록 갱신
        m_TamaSlotPool.ReleaseAll();
        var allTamas = DataManager.Instance.PlayerData.Characters;

        foreach (var tama in allTamas)
        {
            var slot = m_TamaSlotPool.Get();
            slot.SetData(tama);

            // 파티 선택을 위한 클릭 이벤트 오버라이드
            slot.SetOnClickCallback((_) => OnClickTamaSlot(tama, slot));

            // 현재 선택 상태 표시 (간단히 알파값이나 테두리로 연출 가능)
            UpdateSlotSelection(slot, m_SelectedParty.Contains(tama));
        }

        UpdatePartyStatus();
    }

    private void OnClickTamaSlot(TamaData _tama, TamaSlot _slot)
    {
        int maxSize = DataManager.Instance.GameData.GlobalConfigSettingData.MaxDungeonPartySize;

        if (m_SelectedParty.Contains(_tama))
        {
            m_SelectedParty.Remove(_tama);
        }
        else
        {
            if (m_SelectedParty.Count >= maxSize)
            {
                UIManager.Instance.ShowToastMessage($"최대 {maxSize}명까지만 선택할 수 있습니다!");
                return;
            }
            m_SelectedParty.Add(_tama);
        }

        UpdateUI();
    }

    private void UpdateSlotSelection(TamaSlot _slot, bool _isSelected)
    {
        // TODO: 슬롯 UI에 선택됨 표시 (예: 배경색 변경 등)
        var img = _slot.GetComponent<Image>();
        if (img != null) img.color = _isSelected ? Color.cyan : Color.white;
    }

    private void UpdatePartyStatus()
    {
        int maxSize = DataManager.Instance.GameData.GlobalConfigSettingData.MaxDungeonPartySize;
        m_PartyStatusText.SetTextOverride($"파티 인원: {m_SelectedParty.Count} / {maxSize}");
        m_StartBtn.interactable = m_SelectedParty.Count > 0;
    }

    private void OnClickStart()
    {
        if (m_SelectedParty.Count == 0) return;

        CDLogger.Log($"{m_Data.Id} 탐험 시작 버튼 클릭!", CDLogType.UI);
        
        // 1. 팝업 닫기
        UIManager.Instance.ClosePopup<DungeonDetailPopup>();
        UIManager.Instance.ClosePopup<DungeonListPopup>();

        // 2. 파견 연출 및 시뮬레이션 시작 (비동기)
        DungeonManager.Instance.StartExpeditionAsync(m_Data, m_SelectedParty).Forget();
    }
}
