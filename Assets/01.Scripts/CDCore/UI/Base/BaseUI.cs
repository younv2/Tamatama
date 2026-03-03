/*
 BaseUI v0.1

기능 
    - UI 초기화 함수 정의
    - 해당 오브젝트 활성화/비활성화
 Todo
    -
 
 */
using UnityEngine;

namespace CD.Core
{
    public abstract class BaseUI : MonoBehaviour
    {
        private bool isInit = false;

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
            if (!isInit)
            {
                OnInit();
            }
            UpdateUI();
        }

        public abstract void OnInit();
        public abstract void UpdateUI();
    }

}
