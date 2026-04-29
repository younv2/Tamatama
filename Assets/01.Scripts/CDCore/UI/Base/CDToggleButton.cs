/*
    CDToggleButton v0.1
    기능: 
        - 단일 토글 버튼 기능 (ON/OFF 상태 관리)
        - CDToggleButtonGroup과 연동하여 그룹 내 단일 선택 지원
        - 상태 변경 시 비주얼 피드백 및 콜백 지원
    Todo: 
*/

using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CD.Core
{
    public class CDToggleButton : CDButton
    {
        [Header("[Visuals]")]
        [SerializeField] private GameObject m_OnObject;
        [SerializeField] private GameObject m_OffObject;

        [SerializeField] private bool m_AutoToggle = true;

        private bool m_IsOn = false;

        public Action<bool> OnStateChange;

        public bool IsOn => m_IsOn;
        public bool AutoToggle { get => m_AutoToggle; set => m_AutoToggle = value; }

        public CDToggleButtonGroup ParentGroup { get; set; }

        protected override void Awake()
        {
            base.Awake();
            AddOnClickCallback((_) => OnClicked());
        }

        private void OnClicked()
        {
            if (ParentGroup != null)
            {
                ParentGroup.OnClickToggle(this);
            }
            else if (m_AutoToggle)
            {
                SetIsOn(!m_IsOn);
            }
        }

        public void SetIsOn(bool _isOn)
        {
            if (m_IsOn == _isOn) return;

            m_IsOn = _isOn;
            UpdateVisual();

            OnStateChange?.Invoke(m_IsOn);
        }

        private void UpdateVisual()
        {
            if (m_OnObject != null) 
                m_OnObject.SetActive(m_IsOn);
            else
                
            if (m_OffObject != null) 
                m_OffObject.SetActive(!m_IsOn);
        }
    }
}
