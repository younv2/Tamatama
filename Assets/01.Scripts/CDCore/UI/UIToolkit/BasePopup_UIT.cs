using UnityEngine;
using UnityEngine.UIElements;

namespace CD.Core.UIToolkit
{
    /// <summary>
    /// UI Toolkit 기반의 팝업 클래스. uGUI의 BasePopup과 유사한 기능을 제공합니다.
    /// </summary>
    public abstract class BasePopup_UIT : BaseUI_UIT
    {
        protected Label m_TitleLabel;
        protected Button m_CloseButton;

        protected override void Awake()
        {
            base.Awake();
            
            // 공통 요소 찾아두기 (네이밍 컨벤션: label-title, btn-close)
            m_TitleLabel = m_Root.Q<Label>("label-title");
            m_CloseButton = m_Root.Q<Button>("btn-close");

            if (m_CloseButton != null)
            {
                m_CloseButton.clicked += OnClose;
            }

            // 타이틀 자동 설정 (클래스 이름 기반)
            if (m_TitleLabel != null)
            {
                SetTitle(GetType().Name.Replace("Popup_UIT", ""));
            }

            OnPopupInit();
        }

        public virtual void OnPopupInit() { }

        public void SetTitle(string _title)
        {
            if (m_TitleLabel != null)
                m_TitleLabel.text = _title;
        }

        public virtual void OnClose()
        {
            UIManager_UIT.Instance.ClosePopup(this);
        }

        public virtual bool OnEscape()
        {
            OnClose();
            return true;
        }
    }
}
