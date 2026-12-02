using CD.Core;
using Cysharp.Threading.Tasks;
using System.Linq;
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
        CDLogger.Log($"[UI] BuildingSlot.SetData: ID={_data.Id}", CDLogType.UI);
        SetGuideKey(_data.Id); // 가이드 타겟 키 설정
        SetClickEvent();
        Init();
    }

    public override void UpdateUI()
    {
        if (m_Data == null) return;

        // 건설 가능 여부 (갯수 제한) 및 이름 표시
        RefreshNameAndLimit();

        // 첫 번째 비용만 간단히 표시
        if (m_CostText != null && m_Data.BuildCost != null && m_Data.BuildCost.Count > 0)
        {
            var firstCost = m_Data.BuildCost.Values.GetEnumerator();
            if (firstCost.MoveNext())
            {
                m_CostText.SetTextOverride($"{firstCost.Current}");
            }
        }

        // SpritePath를 사용하여 아이콘 로드
        if (m_Icon != null && !string.IsNullOrEmpty(m_Data.SpritePath))
        {
            LoadIconAsync(m_Data.SpritePath).Forget();
        }
    }

    private void RefreshNameAndLimit()
    {
        if (m_NameText == null) return;

        // 1. 로컬라이징된 이름 가져오기
        string buildingName = LocalizingManager.Instance.GetText(LocalizationCategory.BuildingName, m_Data.Id);
        
        // 만약 로컬라이징 키가 없거나 플레이스홀더 형태면 ID 사용 (단, 플레이스홀더를 더 명확히 체크)
        if (string.IsNullOrEmpty(buildingName) || buildingName.StartsWith("["))
        {
            buildingName = m_Data.Id;
        }

        // 2. 갯수 제한 체크
        int currentCount = 0;
        if (DataManager.Instance != null && DataManager.Instance.IsInit)
        {
            currentCount = DataManager.Instance.PlayerData.PlacedBuildings.Count(b => b.BuildingId == m_Data.Id);
        }

        string limitStr = "";
        bool isLimitReached = false;
        if (m_Data.MaxCount > 0)
        {
            isLimitReached = currentCount >= m_Data.MaxCount;
            string color = isLimitReached ? "#FF0000" : "#FFFFFF";
            limitStr = $" (<color={color}>{currentCount}/{m_Data.MaxCount}</color>)";
        }

        // 3. 최종 텍스트 적용
        m_NameText.SetTextOverride($"{buildingName}{limitStr}");
        
        // 슬롯 비활성화 시각화
        if (m_Icon != null)
        {
            m_Icon.color = isLimitReached ? Color.gray : Color.white;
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

        // 갯수 제한 체크
        if (m_Data.MaxCount > 0)
        {
            int currentCount = DataManager.Instance.PlayerData.PlacedBuildings.Count(b => b.BuildingId == m_Data.Id);
            if (currentCount >= m_Data.MaxCount)
            {
                UIManager.Instance.ShowToastMessage(LocalizingManager.Instance.GetText(LocalizationCategory.Common, "BuildingLimitReached"));
                return;
            }
        }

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