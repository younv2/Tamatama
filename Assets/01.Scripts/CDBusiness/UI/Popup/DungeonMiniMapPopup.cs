using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using CD.Core;
using Cysharp.Threading.Tasks;
using TMPro;
using System.Linq;

/// <summary>
/// 던전 탐험 실시간 관찰 미니맵 팝업 (예약 시스템 통합 버전)
/// </summary>
public class DungeonMiniMapPopup : BasePopup
{
    [Header("MiniMap")]
    [SerializeField] private DungeonMiniMap m_MiniMap;
    
    [Header("Party Status")]
    [SerializeField] private Transform m_PartySlotContainer;
    [SerializeField] private TamaSlot m_PartySlotPrefab;

    [Header("Dungeon Tabs")]
    [SerializeField] private CDToggleButtonGroup m_TabGroup; 
    [SerializeField] private CDToggleButton m_TabPrefab;     

    [Header("Events & Logs")]
    [SerializeField] private TextUI m_LogItemPrefab;
    [SerializeField] private ScrollRect m_LogScroll;
    [SerializeField] private Slider m_DecisionTimerBar;
    [SerializeField] private int m_MaxLogCount = 100;

    private DungeonSimulator m_Simulator;
    private List<TamaData> m_Party;
    private List<TamaSlot> m_PartySlots = new List<TamaSlot>();
    private Dictionary<CDToggleButton, DungeonSimulator> m_TabToSimMap = new Dictionary<CDToggleButton, DungeonSimulator>();

    private SimpleObjectPool<TextUI> m_LogPool = new SimpleObjectPool<TextUI>();
    private List<TextUI> m_ActiveLogs = new List<TextUI>();

    public override void OnPopupInit()
    {
        if (m_PartySlotPrefab != null) m_PartySlotPrefab.gameObject.SetActive(false);
        if (m_TabPrefab != null) m_TabPrefab.gameObject.SetActive(false);
        if (m_DecisionTimerBar != null) m_DecisionTimerBar.gameObject.SetActive(false);

        if (m_LogItemPrefab != null && m_LogScroll != null)
        {
            m_LogPool.Init(m_LogItemPrefab, m_LogScroll.content);
            m_LogItemPrefab.gameObject.SetActive(false);
        }

        if (m_TabGroup != null)
        {
            m_TabGroup.OnToggleChanged = (prev, curr) => 
            {
                if (curr != null && m_TabToSimMap.TryGetValue(curr, out var targetSim))
                {
                    SwitchDungeon(targetSim);
                }
            };
        }
    }

    public override void Show()
    {
        base.Show();
        RefreshDungeonTabs();

        if (m_Simulator == null)
        {
            var activeSims = DungeonManager.Instance.ActiveSimulators;
            if (activeSims != null && activeSims.Count > 0)
            {
                var firstSim = activeSims[0];
                SetData(firstSim, firstSim.Map, firstSim.Party);
            }
            else
            {
                AddLog("[안내] 현재 진행 중인 탐험이 없습니다.");
            }
        }
    }

    public void SetData(DungeonSimulator _simulator, DungeonMap _map, List<TamaData> _party)
    {
        if (m_Simulator != null && m_Simulator != _simulator)
        {
            m_Simulator.OnLogAdded -= AddLog;
            m_Simulator.OnDecisionWaitStarted -= OnDecisionStarted;
            m_Simulator.OnStateChanged -= UpdateUI;
        }

        m_Simulator = _simulator;
        m_Party = _party;
        
        if (m_Simulator != null)
        {
            m_Simulator.OnLogAdded += AddLog;
            m_Simulator.OnDecisionWaitStarted += OnDecisionStarted;
            m_Simulator.OnStateChanged += UpdateUI;
        }

        if (m_MiniMap != null)
        {
            // 미니맵에 시뮬레이터도 함께 전달 (예약 처리용)
            m_MiniMap.Init(_map, m_Simulator);
        }
        
        InitPartySlots();
        RefreshDungeonTabs();

        if (m_Simulator != null)
        {
            AddLog($"[시스템] {m_Simulator.DungeonData.Id} 탐험 관찰을 시작합니다.");
        }
    }

    private void OnDecisionStarted(float _duration)
    {
        StartDecisionTimer(_duration).Forget();
    }

    private void RefreshDungeonTabs()
    {
        foreach (var tab in m_TabToSimMap.Keys) if (tab != null) Destroy(tab.gameObject);
        m_TabToSimMap.Clear();

        var activeSims = DungeonManager.Instance.ActiveSimulators;
        if (activeSims == null || activeSims.Count == 0) return;

        foreach (var sim in activeSims)
        {
            CDToggleButton newTab = Instantiate(m_TabPrefab, m_TabGroup.transform);
            newTab.gameObject.SetActive(true);
            newTab.SetText(sim.DungeonData.Id);
            newTab.ParentGroup = m_TabGroup; 
            
            m_TabToSimMap.Add(newTab, sim);
            if (sim == m_Simulator) newTab.SetIsOn(true);
        }
    }

    public void SwitchDungeon(DungeonSimulator _targetSim)
    {
        if (_targetSim == null || m_Simulator == _targetSim) return;
        ClearLogs();
        SetData(_targetSim, _targetSim.Map, _targetSim.Party);
    }

    private void InitPartySlots()
    {
        foreach (var slot in m_PartySlots) if (slot != null) Destroy(slot.gameObject);
        m_PartySlots.Clear();

        if (m_Party == null) return;

        foreach (var tama in m_Party)
        {
            var slot = Instantiate(m_PartySlotPrefab, m_PartySlotContainer);
            slot.gameObject.SetActive(true);
            slot.SetData(tama); 
            m_PartySlots.Add(slot);
        }
    }

    private float m_UpdateTimer = 0f;
    private const float UPDATE_INTERVAL = 0.1f; // 10 FPS로 제한

    private void Update()
    {
        m_UpdateTimer += Time.deltaTime;
        if (m_UpdateTimer >= UPDATE_INTERVAL)
        {
            m_UpdateTimer = 0f;
            UpdateUI();
        }
    }

    public override void UpdateUI()
    {
        if (m_Simulator == null || m_Party == null) return;
        if (m_MiniMap != null) m_MiniMap.Refresh();

        for (int i = 0; i < m_Party.Count; i++)
        {
            if (i < m_PartySlots.Count && m_PartySlots[i] != null) m_PartySlots[i].UpdateUI(); 
        }
    }

    public void AddLog(string _msg)
    {
        if (m_LogPool == null || m_LogScroll == null) return;

        if (m_ActiveLogs.Count >= m_MaxLogCount)
        {
            var oldest = m_ActiveLogs[0];
            m_LogPool.Release(oldest);
            m_ActiveLogs.RemoveAt(0);
        }

        TextUI logSlot = m_LogPool.Get();
        logSlot.transform.SetAsLastSibling();
        logSlot.SetTextOverride(_msg);
        m_ActiveLogs.Add(logSlot);

        ScrollToBottom().Forget();
    }

    private async UniTaskVoid ScrollToBottom()
    {
        await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
        if (m_LogScroll != null) m_LogScroll.verticalNormalizedPosition = 0f;
    }

    private void ClearLogs()
    {
        m_LogPool.ReleaseAll();
        m_ActiveLogs.Clear();
    }

    public async UniTask StartDecisionTimer(float _duration)
    {
        if (m_DecisionTimerBar == null) return;
        m_DecisionTimerBar.gameObject.SetActive(true);
        m_DecisionTimerBar.maxValue = _duration;
        m_DecisionTimerBar.value = _duration;

        float elapsed = 0;
        while (elapsed < _duration)
        {
            m_DecisionTimerBar.value = _duration - elapsed;
            await UniTask.Yield(PlayerLoopTiming.Update);
            elapsed += Time.deltaTime;
        }
        m_DecisionTimerBar.gameObject.SetActive(false);
    }
}
