using UnityEngine;
using UnityEngine.UI;
using CD.Core;
using TMPro;

public class EggEncyclopediaSlot : MonoBehaviour
{
    [SerializeField] private Image m_EggIcon;
    [SerializeField] private Image m_Silhouette;
    [SerializeField] private GaugeUI m_ProgressGauge;
    [SerializeField] private TextUI m_PercentText;
    [SerializeField] private Button m_ClickButton;

    private EggSettingDataElement m_Data;
    private EggProgressData m_Progress;
    private System.Action<EggSettingDataElement> m_OnClicked;

    public void SetData(EggSettingDataElement _data, EggProgressData _progress, System.Action<EggSettingDataElement> _onClicked)
    {
        m_Data = _data;
        m_Progress = _progress;
        m_OnClicked = _onClicked;

        RefreshUI();
    }

    private void RefreshUI()
    {
        if (m_Data == null) return;

        // 1. 해금 여부 체크 (한 번이라도 부화했는가)
        bool isUnlocked = m_Progress != null && m_Progress.IsUnlocked;

        // 2. 비주얼 설정
        m_Silhouette.gameObject.SetActive(!isUnlocked);
        // 아이콘은 항상 로드해두되, 실루엣으로 가려짐
        SetEggIcon(m_Data.Id);

        // 3. 수집률 표시
        if (m_ProgressGauge != null)
            m_ProgressGauge.SetGauge(m_Progress.DiscoveryPercent / 100f, true);
        
        if (m_PercentText != null)
            m_PercentText.text = $"{m_Progress.DiscoveryPercent:F0}%";

        // 4. 클릭 이벤트
        m_ClickButton.interactable = isUnlocked;
        m_ClickButton.onClick.RemoveAllListeners();
        m_ClickButton.onClick.AddListener(() => m_OnClicked?.Invoke(m_Data));
    }

    private async void SetEggIcon(string _eggId)
    {
        // 알 아이콘 로드 (Item 아이콘과 동일한 경로 가정)
        var sprite = await ResourcesSystem.Instance.LoadResourceAsync<Sprite>($"Icons/Items/{_eggId}");
        if (sprite != null) m_EggIcon.sprite = sprite;
    }
}
