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
    public class CDButton : UnityEngine.UI.Button, IPointerDownHandler, IPointerUpHandler
    {
        private Action<CDButton> m_OnClick;
        private Action<CDButton> m_OnClicking;

        [SerializeField] private TextUI m_Text;
        public float cooldownTime = 0.2f;
        private float m_LastClickTime = 0f;
        private Coroutine m_HoldCoroutine;

        private bool m_IsLongPressed = false;

        [Header("[Unlock Settings]")]
        [SerializeField] private string m_UnlockKey; // 인스펙터 수동 입력 (최우선)
        private string m_AutoKey; // 자동 생성된 키 (오브젝트명 기반)

        protected override void Awake()
        {
            base.Awake();

            // 오브젝트 이름을 기반으로 자동 키 생성 (예: Btn_Dungeon)
            m_AutoKey = gameObject.name;

            this.onClick.AddListener(HandleClick);
            if (m_Text == null)
            {
                m_Text = GetComponentInChildren<TextUI>(true);
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            string finalKey = string.IsNullOrEmpty(m_UnlockKey) ? m_AutoKey : m_UnlockKey;
            UIGuideManager.Instance.RegisterButton(finalKey, this);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            
            // [수정] 앱 종료 중이거나 인스턴스가 이미 없는 경우 접근 방지
            if (!UIGuideManager.IsQuitting && UIGuideManager.HasInstance)
            {
                string finalKey = string.IsNullOrEmpty(m_UnlockKey) ? m_AutoKey : m_UnlockKey;
                UIGuideManager.Instance.UnregisterButton(finalKey,this);
            }
            
            // 비활성화 시 크기 원복 (가이드 타겟이었을 경우 대비)
            transform.localScale = Vector3.one;
        }

        /// <summary>
        /// 동적 UI를 위해 외부에서 해금 키를 직접 주입합니다.
        /// </summary>
        public void SetUnlockOverrideKey(string _key)
        {
            // [수정] 기존 키 해제 후 새 키로 재등록
            string oldKey = string.IsNullOrEmpty(m_UnlockKey) ? m_AutoKey : m_UnlockKey;

            CDLogger.Log($"[UI] SetUnlockOverrideKey: {oldKey} -> {_key} (Obj: {gameObject.name})", CDLogType.UI);

            if (UIGuideManager.Instance != null) 
                UIGuideManager.Instance.UnregisterButton(oldKey, this);

            m_UnlockKey = _key;

            if (gameObject.activeInHierarchy && UIGuideManager.Instance != null)
                UIGuideManager.Instance.RegisterButton(_key, this);
        }

        public void SetText(string _text)
        {
            if (m_Text != null)
            {
                m_Text.SetTextOverride(_text);
            }
        }
        #region Callback Setting
        public void AddOnClickCallback(Action<CDButton> _callback)
        {
            m_OnClick += _callback;
        }

        public void RemoveOnClickCallback(Action<CDButton> _callback)
        {
            m_OnClick -= _callback;
        }

        public void SetOnClickCallback(Action<CDButton> _callback)
        {
            m_OnClick = _callback;
        }

        public void AddOnClickingCallback(Action<CDButton> _callback)
        {
            m_OnClicking += _callback;
        }

        public void RemoveOnClickingCallback(Action<CDButton> _callback)
        {
            m_OnClicking -= _callback;
        }

        public void SetOnClickingCallback(Action<CDButton> _callback)
        {
            m_OnClicking = _callback;
        }
        #endregion
        private void HandleClick()
        {
            CDLogger.Log($"[UI] CDButton.HandleClick: {gameObject.name}", CDLogType.UI);
            if (m_IsLongPressed)
                return;

            string finalKey = string.IsNullOrEmpty(m_UnlockKey) ? m_AutoKey : m_UnlockKey;

            // [추가] 해금 여부 체크
            if (!ContentUnlockUtil.IsUnlocked(finalKey, true))
            {
                return;
            }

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
            // [추가] 해금 여부 체크 (롱프레스 시작 방지)
            string finalKey = string.IsNullOrEmpty(m_UnlockKey) ? m_AutoKey : m_UnlockKey;
            if (!ContentUnlockUtil.IsUnlocked(finalKey, false)) // 토스트는 HandleClick에서만 띄움
            {
                return;
            }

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
