using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CD.Core.UGUI
{
    public abstract class BaseSlot : BaseUI, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {

        private Coroutine m_LongClickCoroutine;
        private float m_LongPressDuration = 0.5f;
        private bool m_IsLongClick = false;

        private Action<BaseSlot> m_OnClickCallback;
        private Action<BaseSlot> m_OnLongClickCallback;

        public override void Init()
        {
            base.Init();
            UpdateUI();
        }

        public override void UpdateUI() { }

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

        #region 콜백 이벤트 관련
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
