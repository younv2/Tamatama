/*
 BaseUI v0.1

기능 
    - UI 초기화 함수 정의
    - 해당 오브젝트 활성화/비활성화
 Todo
    -
 
 */
using UnityEngine;

namespace CD.Core.UGUI
{
    public abstract class BaseUI : MonoBehaviour
    {
        private bool m_IsInit = false;

        public virtual void Show()
        {
            Init();

            gameObject.SetActive(true);
        }

        public virtual void Hide()
        {
            gameObject.SetActive(false);
        }

        public virtual void Init()
        {
            if (!m_IsInit)
            {
                OnInit();
                m_IsInit = true;
            }
            UpdateUI();
        }

        public abstract void OnInit();
        public abstract void UpdateUI();
    }

}
