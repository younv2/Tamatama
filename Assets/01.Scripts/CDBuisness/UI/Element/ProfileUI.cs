using UnityEngine;
using CD.Core;
using UnityEngine.UI;

public class ProfileUI : MonoBehaviour
{
    [SerializeField] private TextUI m_NameWithTitleText; // [칭호] 닉네임
    [SerializeField] private TextUI m_GradeWithRepText; // 마을 등급 / 평판 수치
    [SerializeField] private TextUI m_PopulationText;   // 👤 현재/최대
    [SerializeField] private TextUI m_MoodText;         // 😊 15%
    
    [Header("[Portrait]")]
    [SerializeField] private RectTransform m_PortraitRoot; // SPUM이 생성될 위치

    public void UpdateUI()
    {
        var pData = DataManager.Instance?.PlayerData;
        if (pData == null) return;

        // ... (기존 정보 업데이트)
        if (m_NameWithTitleText != null) m_NameWithTitleText.text = $"[{pData.Title}] {pData.Nickname}";
        if (m_GradeWithRepText != null) m_GradeWithRepText.text = $"{ProfileSystem.VillageGradeName} / {pData.Reputation:F0}";
        if (m_PopulationText != null) m_PopulationText.text = $"👤 {ProfileSystem.CurrentPopulation}/{ProfileSystem.MaxPopulation}";
        if (m_MoodText != null) m_MoodText.text = $"{ProfileSystem.VillageMoodEmoji} {ProfileSystem.AverageStress:F0}%";

        // [추가] 대표 타마 초상화 갱신 요청
        var repTama = ProfileSystem.RepresentativeTama;
        if (repTama != null && PortraitManager.Instance != null)
        {
            PortraitManager.Instance.UpdatePortrait(repTama).Forget();
        }
    }
}
