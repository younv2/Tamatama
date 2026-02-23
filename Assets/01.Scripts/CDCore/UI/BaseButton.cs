/*
    BaseButton v0.1

    기능 
        - Cooldown을 통한 연속 클릭(광클) 방지

    Todo
        - 
*/

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CD.Core 
{ 
    public class BaseButton : UnityEngine.UI.Button, IPointerDownHandler, IPointerUpHandler
    {
        private Action<BaseButton> m_OnClick;
        private Action<BaseButton> m_OnClicking;

        public float cooldownTime = 0.2f;
        private float m_LastClickTime = 0f;
        private Coroutine m_HoldCoroutine;

        private bool m_IsLongPressed = false;

        protected override void Awake()
        {
            base.Awake();

            this.onClick.AddListener(HandleClick);
        }

        #region Callback Setting
        public void AddOnClickCallback(Action<BaseButton> _callback)
        {
            m_OnClick += _callback;
        }

        public void RemoveOnClickCallback(Action<BaseButton> _callback)
        {
            m_OnClick -= _callback;
        }

        public void SetOnClickCallback(Action<BaseButton> _callback)
        {
            m_OnClick = _callback;
        }

        public void AddOnClickingCallback(Action<BaseButton> _callback)
        {
            m_OnClicking += _callback;
        }

        public void RemoveOnClickingCallback(Action<BaseButton> _callback)
        {
            m_OnClicking -= _callback;
        }

        public void SetOnClickingCallback(Action<BaseButton> _callback)
        {
            m_OnClicking = _callback;
        }
        #endregion
        private void HandleClick()
        {
            if (m_IsLongPressed)
                return;

            if (Time.time - m_LastClickTime < cooldownTime)
            {
                Debug.Log("쿨타임 중입니다!");
                return;
            }

            m_LastClickTime = Time.time;
            m_OnClick?.Invoke(this);
        }
        public override void OnPointerDown(PointerEventData eventData)
        {
            m_IsLongPressed = false;
            base.OnPointerDown(eventData);

            if (m_HoldCoroutine != null) 
                StopCoroutine(m_HoldCoroutine);
            m_HoldCoroutine = StartCoroutine(HoldRoutine());
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);

            if (m_HoldCoroutine != null)
            {
                StopCoroutine(m_HoldCoroutine);
                m_HoldCoroutine = null;
            }
        }

        private IEnumerator HoldRoutine()
        {
            yield return new WaitForSeconds(0.5f);

            m_IsLongPressed = true;

            while (true)
            {
                m_OnClicking?.Invoke(this);

                yield return new WaitForSeconds(0.1f);
            }
        }
    }
}
