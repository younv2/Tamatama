using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using CD.Core;
using CD.Core.UIToolkit;
using Cysharp.Threading.Tasks; // 추가

/// <summary>
/// UI Toolkit 기반의 건설 팝업
/// </summary>
public class BuildingPopup : BasePopup
{
    [SerializeField] private VisualTreeAsset m_ItemTemplate;

    private ScrollView m_ScrollView;
    private Button m_CloseBtn;

    protected override void Awake()
    {
        base.Awake();
        
        m_ScrollView = m_Root.Q<ScrollView>("scroll-view");
        m_CloseBtn = m_Root.Q<Button>("btn-close");

        if (m_CloseBtn != null) m_CloseBtn.clicked += OnClose;
        
        // 데이터 대기 후 갱신
        RefreshListAsync().Forget();
    }

    protected override void OnShow()
    {
        RefreshListAsync().Forget();
    }

    private async UniTaskVoid RefreshListAsync()
    {
        // 1. DataManager가 초기화될 때까지 대기
        await UniTask.WaitUntil(() => DataManager.Instance != null && DataManager.Instance.IsInit);

        // m_ItemTemplate이 비어있다면 수동 로드 시도
        if (m_ItemTemplate == null)
        {
            m_ItemTemplate = await ResourcesSystem.Instance.LoadResourceAsync<VisualTreeAsset>("UIToolkit/BuildingItem.uxml");
        }

        if (m_ItemTemplate == null)
        {
            CDLogger.LogError("BuildingItem 템플릿을 찾을 수 없습니다.", CDLogType.UI);
            return;
        }

        m_ScrollView.Clear();

        // 2. 데이터 가져오기
        var buildingDatas = DataManager.Instance.GameData.BuildingSettingData.BuildingDatas;
        
        if (buildingDatas.Count == 0)
        {
            CDLogger.LogWarning("빌딩 데이터가 비어 있습니다. (로드 실패 가능성)", CDLogType.UI);
            return;
        }

        // 3. 템플릿을 사용하여 리스트 아이템 생성
        foreach (var data in buildingDatas)
        {
            var container = m_ItemTemplate.Instantiate();
            
            container.Q<Label>("label-name").text = data.Name;
            container.Q<Label>("label-desc").text = data.Desc;
            
            var buildBtn = container.Q<Button>("btn-build");
            if (buildBtn != null)
            {
                buildBtn.clicked += () => OnClickBuild(data);
            }

            m_ScrollView.Add(container);
        }
        
        CDLogger.Log($"UI Toolkit 리스트 갱신 완료: {buildingDatas.Count}개", CDLogType.UI);
    }

    private void OnClickBuild(BuildingSettingDataElement _data)
    {
        // 배치 시스템 연동 (기존 로직 그대로 활용!)
        PlacementManager.Instance.StartPlacement(_data.Id, _data.GetSize());
        
        // 팝업 닫기
        Hide();
    }

    protected override void OnHide() { }
}
