using CD.Core;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;

public class TamaSlot : BaseSlot
{
    [Header("[UI Components]")]
    [SerializeField] private Image m_Background;
    [SerializeField] private Image m_ItemIcon;
    [SerializeField] private Image m_ItemEdge;
    [SerializeField] private Image m_JobImage;

    [SerializeField] private TextUI m_NameText;
    [SerializeField] private TextUI m_LevelText;
    [SerializeField] private TextUI m_GradeText;

    [Header("[Settings]")]
    [SerializeField] private PortraitViewType m_ViewType = PortraitViewType.Full;

    private TamaData m_CharacterData;

    public void SetData(TamaData _data)
    {
        m_CharacterData = _data;
        SetClickEvent();
        Init();
    }

    public override void OnInit() { }

    public override void UpdateUI()
    {
        if (m_CharacterData == null)
        {
            ClearSlot();
            return;
        }

        if (m_NameText != null) m_NameText.SetTextOverride(m_CharacterData.Name);
        if (m_LevelText != null) m_LevelText.SetTextOverride($"Lv.{m_CharacterData.Level}");
        
        // 등급 텍스트 및 색상 적용
        if (m_GradeText != null) 
        {
            m_GradeText.SetTextOverride(m_CharacterData.OverallGrade.ToString());
            m_GradeText.color = m_CharacterData.OverallGrade.GetColor();
        }

        // 배경색 적용 (티어 기반, 약간의 투명도 부여)
        if (m_Background != null)
        {
            Color color = m_CharacterData.OverallGrade.GetColor();
            color.a = 0.6f; // 배경은 살짝 투명하게
            m_Background.color = color;
        }

        if(m_JobImage != null)
        {
            m_JobImage.sprite = ResourcesSystem.Instance.LoadResource<Sprite>(DataManager.Instance.GameData.JobSettingData.JobDataDic[m_CharacterData.JobId].IconImage);
        }
        
        // [추가] 타마 개별 초상화 생성 및 적용 (런타임에서만)
        if (Application.isPlaying)
        {
            UpdatePortraitAsync().Forget();
        }
    }

    private async UniTask UpdatePortraitAsync()
    {
        if (m_CharacterData == null || m_ItemIcon == null) return;
        
        var sprite = await TamaManager.Instance.GetPortraitSpriteAsync(m_CharacterData, m_ViewType);
        if (sprite != null)
        {
            m_ItemIcon.sprite = sprite;
        }
    }

    private void SetClickEvent()
    {
        SetOnClickCallback(OnClick);
    }

    private void OnClick(BaseSlot _slot)
    {
        if (m_CharacterData == null) return;

        CDLogger.Log($"타마 상세 정보 팝업 열기: {m_CharacterData.Name}", CDLogType.UI);
        var popup = UIManager.Instance.ShowPopup<TamaDetailPopup>(CanvasType.GNB_Overlay);
        if (popup != null) popup.SetData(m_CharacterData);
    }

    public void SetSelection(bool _isSelected)
    {
        // 선택 상태에 따라 테두리나 배경색 강조
        if (m_ItemEdge != null)
        {
            // 선택 시 노란색/금색 테두리, 미선택 시 기본 색상(또는 투명)
            m_ItemEdge.color = _isSelected ? Color.yellow : Color.white;
            m_ItemEdge.transform.localScale = _isSelected ? Vector3.one * 1.1f : Vector3.one;
        }

        if (m_Background != null)
        {
            // 선택 시 배경 밝기 조절
            float alpha = _isSelected ? 1.0f : 0.6f;
            Color color = m_Background.color;
            color.a = alpha;
            m_Background.color = color;
        }
    }

    public void OnRelease()
    {
        m_CharacterData = null;
        ClearSlot();
    }
}
