using CD.Core;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

/// <summary>
/// 여러 개의 ItemBarUI를 관리하는 컨테이너 클래스
/// HUD나 상점 등에서 동적으로 재화 바를 추가/삭제할 때 사용
/// 프리팹은 ResourcesSystem을 통해 비동기로 로드함
/// </summary>
public class ItemBars : BaseUI
{
    private const string ITEM_BAR_PREFAB_PATH = "Prefabs/UI/Element/ItemBarUI.prefab"; 

    [SerializeField] private Transform m_Container;

    private SimpleObjectPool<ItemBarUI> m_Pool = new();
    private Dictionary<string, ItemBarUI> m_ActiveBars = new();
    
    private List<string> m_PendingItemIds = new();
    private bool m_IsLoading = false;
    private bool m_IsReady = false;

    public override void OnInit()
    {
        if (m_Container == null) m_Container = transform;
        
        LoadPrefabAsync().Forget();
    }

    private async UniTaskVoid LoadPrefabAsync()
    {
        if (m_IsLoading || m_IsReady) return;
        m_IsLoading = true;

        // 1. 리소스 시스템에서 프리팹 로드
        var prefabObj = await ResourcesSystem.Instance.LoadResourceAsync<GameObject>(ITEM_BAR_PREFAB_PATH);
        if (prefabObj == null)
        {
            CDLogger.LogError($"[ItemBars] 프리팹 로드 실패: {ITEM_BAR_PREFAB_PATH}");
            m_IsLoading = false;
            return;
        }

        var barComponent = prefabObj.GetComponent<ItemBarUI>();
        if (barComponent == null)
        {
            CDLogger.LogError($"[ItemBars] 프리팹에 ItemBarUI 컴포넌트가 없습니다.");
            m_IsLoading = false;
            return;
        }

        // 2. 풀 초기화
        m_Pool.Init(barComponent, m_Container);
        m_IsReady = true;
        m_IsLoading = false;

        // 3. 대기열에 있던 바들 생성
        foreach (var id in m_PendingItemIds)
        {
            AddBar(id);
        }
        m_PendingItemIds.Clear();
    }

    /// <summary>
    /// 특정 아이템 바를 추가 (이미 있으면 무시)
    /// </summary>
    public void AddBar(string _itemId)
    {
        if (string.IsNullOrEmpty(_itemId)) return;
        if (m_ActiveBars.ContainsKey(_itemId)) return;

        // 아직 준비 안 됐으면 대기열로
        if (!m_IsReady)
        {
            if (!m_PendingItemIds.Contains(_itemId))
                m_PendingItemIds.Add(_itemId);
            return;
        }

        var bar = m_Pool.Get();
        bar.SetTargetItem(_itemId);
        bar.Show();
        
        m_ActiveBars.Add(_itemId, bar);
    }

    /// <summary>
    /// 특정 아이템 바를 제거
    /// </summary>
    public void RemoveBar(string _itemId)
    {
        if (m_ActiveBars.TryGetValue(_itemId, out var bar))
        {
            m_Pool.Release(bar);
            m_ActiveBars.Remove(_itemId);
        }
        m_PendingItemIds.Remove(_itemId);
    }

    /// <summary>
    /// 현재 표시할 아이템 바 리스트를 한꺼번에 설정
    /// </summary>
    public void SetBars(IEnumerable<string> _itemIds)
    {
        Clear();
        if (_itemIds == null) return;
        
        foreach (var id in _itemIds)
        {
            AddBar(id);
        }
    }

    public void Clear()
    {
        m_Pool.ReleaseAll();
        m_ActiveBars.Clear();
        m_PendingItemIds.Clear();
    }

    public override void UpdateUI()
    {
        // 자식인 ItemBarUI들이 스스로 이벤트를 구독하여 갱신하므로, 
        // 부모 레벨에서 주기적으로 호출할 필요가 없습니다.
    }
}
