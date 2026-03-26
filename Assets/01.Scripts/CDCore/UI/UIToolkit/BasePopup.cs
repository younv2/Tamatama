using UnityEngine;
using UnityEngine.UIElements;

namespace CD.Core.UIToolkit
{
    /// <summary>
    /// UI Toolkit 기반의 팝업 클래스. uGUI의 BasePopup과 유사한 기능을 제공합니다.
    /// </summary>
    public abstract class BasePopup : BaseUI
    {
        protected Label m_TitleLabel;
        protected Button m_CloseBtn;
        protected VisualElement m_CloseCensor;

        private bool m_IsPopupInit = false;

        protected override void Awake()
        {
            base.Awake();
            InternalInit();
        }

        private void InternalInit()
        {
            if (m_IsPopupInit) return;

            // 공통 요소 찾아두기
            m_TitleLabel = m_Root.Q<Label>("label-title");
            m_CloseBtn = m_Root.Q<Button>("btn-close");
            
            // 클로즈 센서 검색 (censor, bg, background 순으로 검색)
            m_CloseCensor = m_Root.Q<VisualElement>("censor") ?? 
                            m_Root.Q<VisualElement>("bg") ?? 
                            m_Root.Q<VisualElement>("background");

            // 닫기 버튼 바인딩
            if (m_CloseBtn != null)
            {
                m_CloseBtn.clicked += OnClose;
            }

            // 외곽 클릭(Censor) 바인딩
            if (m_CloseCensor != null)
            {
                m_CloseCensor.RegisterCallback<ClickEvent>(evt => 
                {
                    // 클릭된 대상이 정확히 센서(배경)일 때만 동작
                    if (evt.target == m_CloseCensor)
                    {
                        OnClose();
                        evt.StopPropagation(); // 이벤트 전파 방지
                    }
                });
            }

            // 타이틀 자동 설정 (클래스 이름 기반)
            if (m_TitleLabel != null)
            {
                string defaultTitle = GetType().Name.Replace("Popup", "");
                SetTitle(defaultTitle);
            }

            OnPopupInit();
            m_IsPopupInit = true;
        }

        /// <summary>
        /// 팝업이 처음 생성될 때 호출되는 초기화 메서드
        /// </summary>
        public virtual void OnPopupInit() { }

        public void SetTitle(string _title)
        {
            if (m_TitleLabel != null)
                m_TitleLabel.text = _title;
        }

        public virtual void OnClose()
        {
            UIManager.Instance.ClosePopup(this);
        }

        public virtual bool OnEscape()
        {
            OnClose();
            return true;
        }

        protected override void OnShow() 
        {
            if (!m_IsPopupInit) InternalInit();
            // 팝업이 보일 때마다 필요한 공통 로직이 있다면 여기에 추가
        }

        protected override void OnHide() 
        {
            // 팝업이 숨겨질 때마다 필요한 공통 로직이 있다면 여기에 추가
        }
    }
}
