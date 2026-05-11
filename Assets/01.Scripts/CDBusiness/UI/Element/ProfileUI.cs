using UnityEngine;
using CD.Core;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;

public class ProfileUI : MonoBehaviour
{
    [SerializeField] private TextUI m_NameWithTitleText; // [칭호] 닉네임
    [SerializeField] private TextUI m_GradeWithRepText; // 마을 등급 / 평판 수치
    [SerializeField] private TextUI m_PopulationText;   // 👤 현재/최대
    [SerializeField] private TextUI m_MoodText;         // 😊 15%
    
    [Header("[Portrait]")]
    [SerializeField] private RawImage m_PortraitImage; // 초상화가 표시될 UI

    private void Awake()
    {
        ProfileSystem.OnPopulationChanged += UpdateUI;
    }

    private void OnDestroy()
    {
        ProfileSystem.OnPopulationChanged -= UpdateUI;
    }

    public void UpdateUI()
    {
        var pData = DataManager.Instance?.PlayerData;
        if (pData == null) return;

        // ... (기존 정보 업데이트)
        if (m_NameWithTitleText != null) m_NameWithTitleText.SetTextOverride($"[{pData.Title}] {pData.Nickname}");
        if (m_GradeWithRepText != null) m_GradeWithRepText.SetTextOverride($"{ProfileSystem.VillageGradeName} / {pData.Reputation:F0}");
        if (m_PopulationText != null) m_PopulationText.SetTextOverride($"👤 {ProfileSystem.CurrentPopulation}/{ProfileSystem.MaxPopulation}");
        if (m_MoodText != null) m_MoodText.SetTextOverride($"{ProfileSystem.VillageMoodEmoji} {ProfileSystem.AverageStress:F0}%");

        // [추가] 대표 타마 초상화 갱신 요청 (런타임에서만)
        if (Application.isPlaying)
        {
            var repTama = ProfileSystem.RepresentativeTama;
            if (repTama != null && TamaManager.Instance != null)
            {
                UpdateProfilePortrait(repTama).Forget();
            }
        }
    }

    private async UniTask UpdateProfilePortrait(TamaData _data)
    {
        var sprite = await TamaManager.Instance.GetPortraitSpriteAsync(_data, PortraitViewType.Face);
        if (m_PortraitImage != null && sprite != null)
        {
            m_PortraitImage.texture = sprite.texture;
        }
    }
}
