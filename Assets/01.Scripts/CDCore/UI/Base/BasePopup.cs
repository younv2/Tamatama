/*
 BasePopup v0.1

기능 
    - 기본 팝업 기능
    - 
 Todo
    -
 
 */
using DG.Tweening;
using Unity.VisualScripting;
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

        public override void Show()
        {
            base.Show();

            // [수정] DOTweenAnimation 완전 초기화 후 재생 (Rewind -> Restart)
            var anims = GetComponentsInChildren<DOTweenAnimation>();
            foreach (var anim in anims)
            {
                anim.DORewind();
                anim.DORestart();
            }
        }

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

            if (m_TitleTxt != null)
            {
                string category = GetType().Name;
                m_TitleTxt.SetCategoryAndKey(category, "Title");
            }
            
            OnPopupInit();
        }

        public void SetTitle(string _title)
        {
            if (m_TitleTxt != null)
                m_TitleTxt.text = _title;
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

