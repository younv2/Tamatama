using CD.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class BuildingSlot : BaseSlot
{
    [Header("[UI Components]")]
    [SerializeField] private Image m_Icon;
    [SerializeField] private TextUI m_NameText;
    [SerializeField] private TextUI m_CostText;

    private BuildingSettingDataElement m_Data;

    public override void OnInit()
    {
    }
    public void SetData(BuildingSettingDataElement _data)
    {
        m_Data = _data;
        SetClickEvent();
        Init();
    }

    public override void UpdateUI()
    {
        if (m_Data == null) return;

        // 로컬라이징된 이름 표시
        if (m_NameText != null) m_NameText.text = LocalizingManager.Instance.GetText(LocalizationCategory.BuildingName, m_Data.Id);

        // 첫 번째 비용만 간단히 표시
        if (m_CostText != null && m_Data.BuildCost != null && m_Data.BuildCost.Count > 0)
        {
            var firstCost = m_Data.BuildCost.Values.GetEnumerator();
            if (firstCost.MoveNext())
            {
                m_CostText.text = $"{firstCost.Current}";
            }
        }

        // [수정] SpritePath를 사용하여 아이콘 로드
        if (m_Icon != null && !string.IsNullOrEmpty(m_Data.SpritePath))
        {
            LoadIconAsync(m_Data.SpritePath).Forget();
        }
    }

    private async UniTaskVoid LoadIconAsync(string _spritePath)
    {
        var sprite = await ResourcesSystem.Instance.LoadResourceAsync<Sprite>(_spritePath);
        if (sprite != null && m_Icon != null)
        {
            m_Icon.sprite = sprite;
        }
    }

    private void SetClickEvent()
    {
        SetOnClickCallback(OnClick);
    }

    private void OnClick(BaseSlot _slot)
    {
        if (m_Data == null) return;

        CDLogger.Log($"건물 건설 시작: {m_Data.Id}", CDLogType.UI);
        
        // 1. 팝업 닫기
        UIManager.Instance.ClosePopup<BuildingPopup>();

        // 2. 배치 매니저에게 건설 요청 (사이즈와 경로 전달)
        PlacementManager.Instance.StartPlacement(m_Data.Id, m_Data.GetSize(), m_Data.SpritePath);
    }

    public void OnRelease()
    {
        m_Data = null;
        ClearSlot();
    }

    
}
