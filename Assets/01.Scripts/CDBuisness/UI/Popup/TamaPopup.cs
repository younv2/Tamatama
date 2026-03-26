using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using CD.Core;
using CD.Core.UIToolkit;
using Cysharp.Threading.Tasks;

public class TamaPopup : BasePopup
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
    }

    protected override void OnShow()
    {
        RefreshListAsync().Forget();
    }

    private async UniTaskVoid RefreshListAsync()
    {
        await UniTask.WaitUntil(() => DataManager.Instance != null && DataManager.Instance.IsInit);

        m_ScrollView.Clear();

        var characters = DataManager.Instance.PlayerData.Characters;
        
        if (characters == null || characters.Count == 0)
        {
            CDLogger.Log("보유한 타마가 없습니다.", CDLogType.UI);
            return;
        }

        foreach (var charData in characters)
        {
            var itemAsset = m_ItemTemplate.Instantiate();
            // TemplateContainer에서 실제 스타일이 적용된 자식(.tama-item)을 가져옴
            var root = itemAsset.Q<VisualElement>(null, "tama-item"); 

            // 데이터 바인딩
            root.Q<Label>("label-name").text = $"Lv.{charData.Level} {charData.Name}";
            root.Q<Label>("label-grade").text = charData.OverallGrade.ToString();
            
            // 등급별 스타일 클래스 추가
            ApplyGradeStyle(root, charData.OverallGrade);

            // 클릭 이벤트 (상세 팝업 열기)
            root.RegisterCallback<ClickEvent>(evt => OnClickTama(charData));

            m_ScrollView.Add(root);
        }
        
        CDLogger.Log($"TamaPopup 리스트 갱신 완료: {characters.Count}개", CDLogType.UI);
    }

    private void ApplyGradeStyle(VisualElement _root, StatGrade _grade)
    {
        _root.RemoveFromClassList("grade-sss");
        _root.RemoveFromClassList("grade-ss");
        _root.RemoveFromClassList("grade-s");
        _root.RemoveFromClassList("grade-a");
        _root.RemoveFromClassList("grade-b");

        string gradeClass = $"grade-{_grade.ToString().ToLower()}";
        _root.AddToClassList(gradeClass);
    }

    private void OnClickTama(CharacterData _data)
    {
        // UI Toolkit 상세 팝업 호출 및 데이터 전달
        CD.Core.UIToolkit.UIManager.Instance.ShowPopupAsync<TamaDetailPopup>().ContinueWith(popup => 
        {
            if (popup != null)
            {
                popup.SetData(_data);
            }
        }).Forget();
    }

    protected override void OnHide() { }

    public override void OnClose()
    {
        UIManager.Instance.ClosePopup(this);
    }
}
