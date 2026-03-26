using UnityEngine;
using UnityEngine.UIElements;
using CD.Core;

/// <summary>
/// UI Toolkit용 타마 슬롯 컨트롤러. 
/// </summary>
public class TamaSlot
{
    private VisualElement m_Root;
    private Label m_NameLabel;
    private Label m_GradeLabel;
    
    private CharacterData m_Data;

    public VisualElement Root => m_Root;

    public TamaSlot(VisualElement _root)
    {
        m_Root = _root.Q<VisualElement>(null, "tama-item"); // 템플릿의 실제 루트 찾기
        m_NameLabel = m_Root.Q<Label>("label-name");
        m_GradeLabel = m_Root.Q<Label>("label-grade");

        m_Root.RegisterCallback<ClickEvent>(OnClick);
    }

    public void SetData(CharacterData _data)
    {
        m_Data = _data;
        
        m_NameLabel.text = $"Lv.{_data.Level} {_data.Name}";
        m_GradeLabel.text = _data.OverallGrade.ToString();
        
        ApplyGradeStyle(_data.OverallGrade);
    }

    private void ApplyGradeStyle(StatGrade _grade)
    {
        m_Root.RemoveFromClassList("grade-sss");
        m_Root.RemoveFromClassList("grade-ss");
        m_Root.RemoveFromClassList("grade-s");
        m_Root.RemoveFromClassList("grade-a");
        m_Root.RemoveFromClassList("grade-b");

        string gradeClass = $"grade-{_grade.ToString().ToLower()}";
        m_Root.AddToClassList(gradeClass);
    }

    private void OnClick(ClickEvent _evt)
    {
        if (m_Data == null) return;
        
        var popup = CD.Core.UIToolkit.UIManager.Instance.ShowPopupAsync<TamaDetailPopup>(CanvasType.HUD_Overlay);
        // popup.SetData(m_Data);
    }
}
