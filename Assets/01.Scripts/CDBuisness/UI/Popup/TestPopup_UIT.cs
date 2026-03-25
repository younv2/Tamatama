using UnityEngine;
using UnityEngine.UIElements;
using CD.Core;
using CD.Core.UIToolkit;

namespace CD.Buisness.UI.Popup
{
    /// <summary>
    /// UI Toolkit 첫 테스트를 위한 샘플 팝업
    /// </summary>
    public class TestPopup_UIT : BasePopup_UIT
    {
        private Label m_TitleLabel;
        private Button m_ActionBtn;
        private Button m_CloseBtn;

        protected override void Awake()
        {
            base.Awake();
            
            // 1. Root에서 필요한 요소들 찾아두기 (Q<T>는 Query의 약자입니다)
            m_TitleLabel = m_Root.Q<Label>("label-title");
            m_ActionBtn = m_Root.Q<Button>("btn-action");
            m_CloseBtn = m_Root.Q<Button>("btn-close");

            // 2. 이벤트 바인딩
            m_ActionBtn.clicked += OnClickAction;
            m_CloseBtn.clicked += OnClose;
        }

        protected override void OnShow()
        {
            m_TitleLabel.text = "안녕! UI Toolkit!";
            CDLogger.Log("TestPopup_UIT 열림", CDLogType.UI);
        }

        protected override void OnHide()
        {
            CDLogger.Log("TestPopup_UIT 닫힘", CDLogType.UI);
        }

        private void OnClickAction()
        {
            m_TitleLabel.text = "버튼이 눌렸어!";
            CDLogger.Log("Action 버튼 클릭됨", CDLogType.UI);
        }

        public override void OnClose()
        {
            base.OnClose();
            Hide();
        }
    }
}
