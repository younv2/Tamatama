using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CD.Core
{
    public abstract class BaseSlot : BaseUI, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private string m_GuideKey = string.Empty;

        private Coroutine m_LongClickCoroutine;
        private float m_LongPressDuration = 0.5f;
        private bool m_IsLongClick = false;

        private Action<BaseSlot> m_OnClickCallback;
        private Action<BaseSlot> m_OnLongClickCallback;

        public override void Init()
        {
            base.Init();
        }

        public override void UpdateUI() { }

        protected virtual void OnEnable()
        {
            if (!string.IsNullOrEmpty(m_GuideKey))
            {
                UIGuideManager.Instance.RegisterTarget(m_GuideKey, this);
            }
        }

        protected virtual void OnDisable()
        {
            if (!UIGuideManager.IsQuitting && UIGuideManager.HasInstance && !string.IsNullOrEmpty(m_GuideKey))
            {
                UIGuideManager.Instance.UnregisterTarget(m_GuideKey, this);
            }
        }

        private void OnClick()
        {
            m_OnClickCallback?.Invoke(this);
        }
        private void OnLongClick()
        {
            m_OnLongClickCallback?.Invoke(this);
        }

        public void OnPointerDown(PointerEventData _eventData)
        {
            m_IsLongClick = false;
            CancelLongClick();
            m_LongClickCoroutine = StartCoroutine(LongPressTimer());
        }

        public void OnPointerUp(PointerEventData _eventData) => CancelLongClick();
        public void OnPointerExit(PointerEventData _eventData) => CancelLongClick();

        private void CancelLongClick()
        {
            if (m_LongClickCoroutine != null)
            {
                StopCoroutine(m_LongClickCoroutine);
                m_LongClickCoroutine = null;
            }
        }

        public void OnPointerClick(PointerEventData _eventData)
        {
            if (!m_IsLongClick)
            {
                OnClick();
            }
        }

        private IEnumerator LongPressTimer()
        {
            yield return new WaitForSecondsRealtime(m_LongPressDuration);

            m_IsLongClick = true;
            OnLongClick();

            m_LongClickCoroutine = null;
        }

        public virtual void ClearSlot()
        {
            CancelLongClick();

            m_OnClickCallback = null;
            m_OnLongClickCallback = null;
        }

        /// <summary>
        /// 슬롯을 가이드 시스템의 타겟으로 등록하기 위한 키를 설정합니다.
        /// </summary>
        public void SetGuideKey(string _key)
        {
            if (!string.IsNullOrEmpty(m_GuideKey) && UIGuideManager.Instance != null)
                UIGuideManager.Instance.UnregisterTarget(m_GuideKey, this);

            m_GuideKey = _key;

            if (gameObject.activeInHierarchy && UIGuideManager.Instance != null)
                UIGuideManager.Instance.RegisterTarget(m_GuideKey, this);
        }

        #region 클릭 이벤트 등록 관련
        public void SetOnClickCallback(Action<BaseSlot> _callback)
        {
            m_OnClickCallback = _callback;
        }
        public void SetOnLongClickCallback(Action<BaseSlot> _callback)
        {
            m_OnLongClickCallback = _callback;
        }
        #endregion
    }
}
