/*
    CDToggleButtonGroup v0.1
    기능: 
        - 여러 개의 토글 버튼을 그룹으로 묶어 하나만 선택되도록 관리 (GNB 등)
        - 선택된 토글이 바뀔 때 콜백 및 사운드 지원
    Todo: 
*/

using System;
using System.Collections.Generic;
using UnityEngine;
using CD.Core;

namespace CD.Core
{
    public class CDToggleButtonGroup : MonoBehaviour
    {
        [SerializeField] private List<CDToggleButton> m_ToggleList = new();
        [SerializeField] private bool m_UseSound = true;
        [SerializeField] private string m_ToggleChangeSfxPath = ""; // ResourcesSystem이나 SoundManager에서 쓸 경로

        [Header("[Options]")]
        [SerializeField] [Tooltip("선택된 토글을 다시 눌러서 끌 수 있는지 여부")]
        private bool m_AllowOffState = false;

        private CDToggleButton m_SelectedToggle;
        private int m_SelectedIndex = -1;

        // 콜백 정의
        private Action<CDToggleButton, CDToggleButton> m_OnToggleChange; // Previous, Current
        private Action<CDToggleButton, bool> m_OnButtonStateChange; // Target, IsOn
        private Func<CDToggleButton, CDToggleButton, bool> m_OnBeforeChange; // Pre-validation

        public int SelectedIndex => m_SelectedIndex;
        public CDToggleButton SelectedToggle => m_SelectedToggle;

        private void Awake()
        {
            InitGroup();
        }

        public void InitGroup()
        {
            if (m_ToggleList == null || m_ToggleList.Count == 0) return;

            for (int i = 0; i < m_ToggleList.Count; i++)
            {
                var toggle = m_ToggleList[i];
                if (toggle == null)
                {
                    CDLogger.LogWarning($"[CDToggleButtonGroup] {gameObject.name}의 {i}번째 토글이 비어있습니다.", CDLogType.UI);
                    continue;
                }

                toggle.ParentGroup = this;
                toggle.SetIsOn(false, false);
                toggle.SetCallbackInternal(OnToggleStateChanged);
            }

            // 초기 선택 설정 (GNB라면 보통 0번 선택)
            if (m_ToggleList.Count > 0)
            {
                SelectToggle(0, false);
            }
        }

        #region Public Methods

        public void SetOnToggleChangeCallback(Action<CDToggleButton, CDToggleButton> _callback) => m_OnToggleChange = _callback;
        public void SetOnBeforeToggleChangeCallback(Func<CDToggleButton, CDToggleButton, bool> _callback) => m_OnBeforeChange = _callback;
        public void SetOnButtonStateChangeCallback(Action<CDToggleButton, bool> _callback) => m_OnButtonStateChange = _callback;

        public void SelectToggle(int _index, bool _invokeCallback = true)
        {
            if (_index < 0 || _index >= m_ToggleList.Count) return;

            var target = m_ToggleList[_index];
            if (target == null) return;

            // 이미 켜져있는걸 다시 누른 경우
            if (target == m_SelectedToggle)
            {
                if (m_AllowOffState)
                {
                    target.SetIsOn(false, _invokeCallback);
                    m_SelectedToggle = null;
                    m_SelectedIndex = -1;
                }
                else
                {
                    // 꺼지는걸 허용하지 않으면 아무것도 안함 (혹은 강제 On)
                    target.SetIsOn(true, false);
                }
                return;
            }

            target.SetIsOn(true, _invokeCallback);
        }

        public void Clear()
        {
            foreach (var toggle in m_ToggleList)
            {
                if (toggle != null) toggle.SetCallbackInternal(null);
            }
            m_ToggleList.Clear();
            m_SelectedToggle = null;
            m_SelectedIndex = -1;
        }

        #endregion

        private void OnToggleStateChanged(CDToggleButton _target, bool _isOn)
        {
            if (_isOn)
            {
                CDToggleButton prev = m_SelectedToggle;
                int prevIndex = m_SelectedIndex;

                // Validation 체크 (바꾸기 전에 허용할지)
                if (m_OnBeforeChange != null && !m_OnBeforeChange.Invoke(prev, _target))
                {
                    // 취소 시 이전 상태 복구
                    _target.SetIsOn(false, false);
                    if (prev != null) prev.SetIsOn(true, false);
                    return;
                }

                // 다른 토글들 끄기
                for (int i = 0; i < m_ToggleList.Count; i++)
                {
                    var toggle = m_ToggleList[i];
                    if (toggle == _target)
                    {
                        m_SelectedIndex = i;
                        m_SelectedToggle = toggle;
                    }
                    else
                    {
                        if (toggle.IsOn) toggle.SetIsOn(false, false);
                    }
                }

                // 사운드 재생
                if (m_UseSound && !string.IsNullOrEmpty(m_ToggleChangeSfxPath))
                {
                    SoundManager.Instance.PlaySfx(m_ToggleChangeSfxPath);
                }

                m_OnToggleChange?.Invoke(prev, _target);
            }
            else
            {
                // 꺼졌을 때, 만약 선택된 대상이었다면 (AllowOffState 상황)
                if (m_SelectedToggle == _target)
                {
                    if (m_AllowOffState)
                    {
                        m_SelectedToggle = null;
                        m_SelectedIndex = -1;
                    }
                    else
                    {
                        // 꺼지는게 허용되지 않으면 강제로 다시 켬
                        _target.SetIsOn(true, false);
                    }
                }
            }

            m_OnButtonStateChange?.Invoke(_target, _isOn);
        }
    }
}
