using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using CD.Core;
using Cysharp.Threading.Tasks;
using TMPro;
using System.Linq;

/// <summary>
/// 던전 탐험 실시간 관찰 미니맵 팝업
/// </summary>
public class DungeonMiniMapPopup : BasePopup
{
    [Header("MiniMap")]
    [SerializeField] private DungeonMiniMap m_MiniMap;
    
    [Header("Party Status")]
    [SerializeField] private Transform m_PartySlotContainer;
    [SerializeField] private TamaSlot m_PartySlotPrefab; // 기존 TamaSlot 재활용

    [Header("Events & Logs")]
    [SerializeField] private TextMeshProUGUI m_LogText;
    [SerializeField] private ScrollRect m_LogScroll;
    [SerializeField] private Slider m_DecisionTimerBar; // 갈림길 대기 게이지

    private DungeonSimulator m_Simulator;
    private List<TamaData> m_Party;
    private List<TamaSlot> m_PartySlots = new();

    public override void OnPopupInit()
    {
        m_PartySlotPrefab.gameObject.SetActive(false);
        m_DecisionTimerBar.gameObject.SetActive(false);
    }

    public void Init(DungeonSimulator _simulator, DungeonMap _map, List<TamaData> _party)
    {
        m_Simulator = _simulator;
        m_Party = _party;
        
        m_MiniMap.Init(_map);
        
        // 파티원 슬롯 생성
        InitPartySlots();

        m_LogText.text = "🚩 탐험을 시작합니다.";
    }

    private void InitPartySlots()
    {
        // 기존 슬롯 제거
        foreach (var slot in m_PartySlots) Destroy(slot.gameObject);
        m_PartySlots.Clear();

        foreach (var tama in m_Party)
        {
            var slot = Instantiate(m_PartySlotPrefab, m_PartySlotContainer);
            slot.gameObject.SetActive(true);
            slot.SetData(tama); // TODO: TamaSlot에 HP/Energy 실시간 연동 기능 확인 필요
            m_PartySlots.Add(slot);
        }
    }

    private void Update()
    {
        if (m_Simulator == null) return;

        // 1. 파티 스탯 실시간 갱신 (HP, Energy 슬라이더 등)
        UpdatePartyStats();

        // 2. 미니맵 갱신 (탐사된 방 강조 등)
        m_MiniMap.Refresh();

        // 3. 결정 대기 타이머 표시 (갈림길 로직 연동)
        // 시뮬레이터가 유저 입력을 기다리는 상태인지 체크하는 필드를 simulator에 추가하면 더 정확합니다.
        // 현재는 단순히 시뮬레이터 내부에서 흐르는 시간을 반영하거나, 별도 이벤트를 받을 수 있습니다.
    }

    private void UpdatePartyStats()
    {
        // 각 슬롯이 들고 있는 TamaData의 실시간 스탯을 UI에 투영
        foreach (var slot in m_PartySlots)
        {
            // slot.RefreshStats(); // TamaSlot에 이런 메서드가 있다고 가정
        }
    }

    public void AddLog(string _msg)
    {
        m_LogText.text += $"\n{_msg}";
        Canvas.ForceUpdateCanvases();
        m_LogScroll.verticalNormalizedPosition = 0f; // 항상 아래로 스크롤
    }

    /// <summary>
    /// 갈림길 발생 시 타이머 게이지 작동
    /// </summary>
    public async UniTask StartDecisionTimer(float _duration)
    {
        m_DecisionTimerBar.gameObject.SetActive(true);
        m_DecisionTimerBar.maxValue = _duration;
        m_DecisionTimerBar.value = _duration;

        float elapsed = 0;
        while (elapsed < _duration)
        {
            m_DecisionTimerBar.value = _duration - elapsed;
            await UniTask.Yield(PlayerLoopTiming.Update);
            elapsed += Time.deltaTime;
            
            // 유저가 이미 선택했다면 조기 종료 가능
        }

        m_DecisionTimerBar.gameObject.SetActive(false);
    }

    public override void UpdateUI()
    {
    }
}
