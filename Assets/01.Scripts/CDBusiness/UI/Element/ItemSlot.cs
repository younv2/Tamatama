using CD.Core;
using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlot : BaseSlot, IPoolable
{
    [Header("[UI Components]")]
    [SerializeField] private Image m_Background;
    [SerializeField] private Image m_ItemIcon;
    [SerializeField] private Image m_ItemEdge;
    [SerializeField] private TextUI m_CountText;

    private BaseInventoryItemData m_ItemData;

    public void SetItem(BaseInventoryItemData _item)
    {
        m_ItemData = _item;
        UpdateUI();
        SetClickEvent();
    }

    public override void OnInit() { }

    public override void UpdateUI()
    {
        if (m_ItemData == null || string.IsNullOrEmpty(m_ItemData.Id))
        {
            ResetVisual();
            return;
        }

        var meta = ItemMetaDataUtil.GetItemMetaData(m_ItemData.Id);
        if (meta != null)
        {
            if (m_ItemIcon != null)
            {
                m_ItemIcon.gameObject.SetActive(true);
                if (!string.IsNullOrEmpty(meta.IconImagePath))
                    LoadIconAsync(meta.IconImagePath).Forget();
            }

            // [등급 연동] 아이템 등급에 따른 테두리 및 배경 색상 변경
            if (m_ItemEdge != null || m_Background != null)
            {
                StatGrade visualGrade = (StatGrade)m_ItemData.Grade;
                Color gradeColor = visualGrade.GetColor();

                if (m_ItemEdge != null)
                {
                    m_ItemEdge.color = gradeColor;
                    m_ItemEdge.gameObject.SetActive(true);
                }

                if (m_Background != null)
                {
                    // 배경은 아이콘이 잘 보이도록 투명도를 낮춰서 적용 (예: 25%)
                    Color bgColor = gradeColor;
                    bgColor.a = 0.25f; 
                    m_Background.color = bgColor;
                }
            }
        }

        if (m_CountText != null)
        {
            m_CountText.SetTextOverride(m_ItemData.Count > 1 ? m_ItemData.Count.ToString() : string.Empty);
            m_CountText.gameObject.SetActive(m_ItemData.Count > 1);
        }
    }

    private void ResetVisual()
    {
        if (m_ItemIcon != null)
        {
            m_ItemIcon.sprite = null;
            m_ItemIcon.gameObject.SetActive(false);
        }

        if (m_CountText != null)
        {
            m_CountText.SetTextOverride(string.Empty);
            m_CountText.gameObject.SetActive(false);
        }
    }

    private async UniTaskVoid LoadIconAsync(string _path)
    {
        var sprite = await ResourcesSystem.Instance.LoadResourceAsync<Sprite>(_path);
        if (sprite != null && m_ItemIcon != null)
        {
            m_ItemIcon.sprite = sprite;
        }
    }

    private void SetClickEvent()
    {
        SetOnClickCallback(OnClick);
        SetOnLongClickCallback(OnLongClick);
    }

    private void OnClick(BaseSlot _slot)
    {
        if (m_ItemData == null) return;

        // [추가] 룬일 경우 룬 전용 팝업 표시
        if (m_ItemData is RuneInventoryItemData runeData)
        {
            var runePopup = UIManager.Instance.ShowPopup<RuneDetailPopup>(CanvasType.HUD_Overlay);
            if (runePopup != null) runePopup.SetRuneData(runeData);
            return;
        }

        var popup = UIManager.Instance.ShowPopup<ItemDetailPopup>(CanvasType.HUD_Overlay);
        if (popup != null) popup.SetItemData(m_ItemData);
    }

    private void OnLongClick(BaseSlot _slot)
    {
        if (m_ItemData == null) return;
        CDLogger.Log("아이템 상세 속성 보여주기", CDLogType.UI);
    }

    public void OnRelease()
    {
        m_ItemData = null;
        ResetVisual();
        ClearSlot();
    }
}
