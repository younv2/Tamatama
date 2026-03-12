/*
 BasePopup v0.1

기능 
    - 기본 팝업 기능
    - 
 Todo
    -
 
 */
using UnityEngine;
using UnityEngine.UI;

namespace CD.Core
{
    public abstract class BasePopup : BaseUI
    {
        [Header("[Base Property]")]
        [SerializeField] private TextUI m_TitleTxt;
        [SerializeField] private CDButton m_CloseBtn;
        [SerializeField] private CDButton m_CloseCensor;

        public override void OnInit()
        {
            if (m_CloseBtn != null)
            {
                m_CloseBtn.onClick.RemoveAllListeners();
                m_CloseBtn.onClick.AddListener(OnClose);
            }
            else
                CDLogger.LogWarning($"[로그]{gameObject.name} - CloseBtn 할당 필요",CDLogType.UI);
            if (m_CloseCensor != null)
            {
                m_CloseCensor.onClick.RemoveAllListeners();
                m_CloseCensor.onClick.AddListener(OnClose);
            }
            else
                CDLogger.LogWarning($"[로그]{gameObject.name} - CloseCensor 할당 필요", CDLogType.UI);

            OnPopupInit();
        }

        public abstract void OnPopupInit();

        public virtual void OnClose()
        {
            UIManager.Instance.ClosePopup(this);
        }

        public virtual bool OnEscape()
        {
            OnClose();
            return true;
        }
    }
}

