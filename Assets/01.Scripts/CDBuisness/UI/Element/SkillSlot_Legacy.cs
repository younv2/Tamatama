/*
using CD.Core;
using CD.Core.UGUI;
using UnityEngine;
using UnityEngine.UI;

public class SkillSlot_Legacy : BaseUI
{
    [SerializeField] private Image m_Icon;
    [SerializeField] private TextUI m_NameText;
    [SerializeField] private TextUI m_TypeText; // Passive/Active

    private string m_SkillId;

    public override void OnInit()
    {
        // 珥덇린?????꾩슂??濡쒖쭅???덈떎硫?異붽?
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
            if (m_NameText != null) m_NameText.text = skillData.Id; // TODO: 濡쒖뺄?쇱씠吏??곸슜
            if (m_TypeText != null) m_TypeText.text = skillData.Type.ToString();
            
            // TODO: ?꾩씠肄?濡쒕뱶 濡쒖쭅 (Addressables ??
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

*/
