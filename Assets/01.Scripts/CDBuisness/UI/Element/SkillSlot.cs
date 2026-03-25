using CD.Core;
using CD.Core.UGUI;
using UnityEngine;
using UnityEngine.UI;

public class SkillSlot : BaseUI
{
    [SerializeField] private Image m_Icon;
    [SerializeField] private TextUI m_NameText;
    [SerializeField] private TextUI m_TypeText; // Passive/Active

    private string m_SkillId;

    public override void OnInit()
    {
        // 초기화 시 필요한 로직이 있다면 추가
    }

    public override void UpdateUI()
    {
        if (string.IsNullOrEmpty(m_SkillId))
        {
            if (m_NameText != null) m_NameText.text = "-";
            if (m_TypeText != null) m_TypeText.text = "";
            return;
        }

        var skillDataDic = DataManager.Instance.GameData.SkillSettingData.SkillDataDic;
        if (skillDataDic.TryGetValue(m_SkillId, out var skillData))
        {
            if (m_NameText != null) m_NameText.text = skillData.Id; // TODO: 로컬라이징 적용
            if (m_TypeText != null) m_TypeText.text = skillData.Type.ToString();
            
            // TODO: 아이콘 로드 로직 (Addressables 등)
        }
        else
        {
            if (m_NameText != null) m_NameText.text = "Unknown Skill";
            if (m_TypeText != null) m_TypeText.text = "";
        }
    }

    public void SetData(string _skillId)
    {
        m_SkillId = _skillId;
        Init();
    }
}
