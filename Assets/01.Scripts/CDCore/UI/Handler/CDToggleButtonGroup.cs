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
using UnityEngine.EventSystems;

namespace CD.Core
{
    public class CDToggleButtonGroup : MonoBehaviour
    {
        [SerializeField] private List<CDToggleButton> m_ToggleList = new();
        [SerializeField] private bool m_AllowOffState = false;

        private CDToggleButton m_SelectedToggle;

        // 콜백: 탭이 바뀔 때 (이전 탭, 새 탭)을 알려줍니다.
        public Action<CDToggleButton, CDToggleButton> OnToggleChanged;

        public CDToggleButton SelectedToggle => m_SelectedToggle;
        public int SelectedIndex => m_ToggleList.IndexOf(m_SelectedToggle);

        private void Awake()
        {
            InitGroup();
        }

        public void InitGroup()
        {
            if (m_ToggleList == null || m_ToggleList.Count == 0) return;

            foreach (var toggle in m_ToggleList)
            {
                if (toggle != null)
                {
                    toggle.ParentGroup = this;
                    toggle.SetIsOn(false);
                }
            }

            OnClickToggle(null);
        }

        public void DeselectAll()
        {
            if (m_SelectedToggle != null)
            {
                m_SelectedToggle.SetIsOn(false);
                m_SelectedToggle = null;
                
            }

            foreach (var toggle in m_ToggleList)
            {
                if (toggle != null) toggle.SetIsOn(false);
            }
        }

        public void OnClickToggle(CDToggleButton _target)
        {
            if (_target == null) return;

            if (m_SelectedToggle == _target)
            {
                if (m_AllowOffState)
                {
                    _target.SetIsOn(false);
                    m_SelectedToggle = null;
                    EventSystem.current.SetSelectedGameObject(null);

                    OnToggleChanged?.Invoke(_target, null);
                }
                return;
            }

            CDToggleButton prev = m_SelectedToggle;

            if (prev != null) prev.SetIsOn(false);

            _target.SetIsOn(true);
            m_SelectedToggle = _target;

            // 최종 이벤트 발생
            OnToggleChanged?.Invoke(prev, _target);
        }
    }
}
