using UnityEngine;
using CD.Core;

public class EncyclopediaPopup : BasePopup
{
    [Header("[Encyclopedia]")]
    [SerializeField] private TabPageController m_TabPageController;

    public override void OnPopupInit()
    {
        // 팝업 초기화 시 필요한 로직이 있다면 추가
        // TabPageController는 내부 Awake/Start에서 자동 초기화됨
    }

    public void OpenPage(int _index)
    {
        if (m_TabPageController != null)
        {
            m_TabPageController.SetPage(_index);
        }
    }

    public override void UpdateUI()
    {
        
    }
}
