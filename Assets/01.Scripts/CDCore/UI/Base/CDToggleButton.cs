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
using UnityEngine.UI;

namespace CD.Core
{
    [RequireComponent(typeof(Button))]
    public class CDToggleButton : MonoBehaviour
    {
        [Header("[Components]")]
        [SerializeField] private Button m_Button;
        
        [Header("[Visuals]")]
        [SerializeField] private GameObject m_OnObject;  // ON 상태일 때 활성화될 오브젝트 (예: 하이라이트 이미지)
        [SerializeField] private GameObject m_OffObject; // OFF 상태일 때 활성화될 오브젝트 (예: 기본 이미지)

        private bool m_IsOn = false;
        private CDToggleButtonGroup m_ParentGroup;
        private Action<CDToggleButton, bool> m_OnStateChangeInternal; // 그룹 매니저용 내부 콜백
        
        public Action<bool> OnStateChange; // 외부 리스너용 콜백

        public bool IsOn => m_IsOn;
        public CDToggleButtonGroup ParentGroup
        {
            get => m_ParentGroup;
            set => m_ParentGroup = value;
        }

        private void Awake()
        {
            if (m_Button == null) m_Button = GetComponent<Button>();
            
            m_Button.onClick.RemoveAllListeners();
            m_Button.onClick.AddListener(OnClicked);
        }

        private void OnClicked()
        {
            // 그룹이 있다면 그룹 매니저에게 판단을 맡깁니다. (이미 켜져있는데 또 누른 경우 처리 등)
            if (m_ParentGroup != null)
            {
                // 그룹 내의 인덱스를 찾아 클릭 이벤트를 넘깁니다.
                // 그룹이 직접 SetIsOn을 호출하게 됩니다.
                m_OnStateChangeInternal?.Invoke(this, !m_IsOn);
            }
            else
            {
                // 그룹이 없는 단독 토글인 경우 자체적으로 상태를 전환합니다.
                SetIsOn(!m_IsOn, true);
            }
        }

        /// <summary>
        /// 토글 상태를 설정합니다.
        /// </summary>
        /// <param name="_isOn">설정할 상태</param>
        /// <param name="_invokeCallback">콜백 호출 여부</param>
        public void SetIsOn(bool _isOn, bool _invokeCallback = true)
        {
            if (m_IsOn == _isOn) return;

            m_IsOn = _isOn;
            UpdateVisual();

            if (_invokeCallback)
            {
                OnStateChange?.Invoke(m_IsOn);
                // 그룹 매니저에게 상태가 바뀌었음을 알림
                m_OnStateChangeInternal?.Invoke(this, m_IsOn);
            }
        }

        /// <summary>
        /// 비주얼 상태를 업데이트합니다.
        /// </summary>
        private void UpdateVisual()
        {
            if (m_OnObject != null) m_OnObject.SetActive(m_IsOn);
            if (m_OffObject != null) m_OffObject.SetActive(!m_IsOn);
        }

        /// <summary>
        /// 그룹 매니저에서 내부 콜백을 등록하기 위해 사용합니다.
        /// </summary>
        public void SetCallbackInternal(Action<CDToggleButton, bool> _callback)
        {
            m_OnStateChangeInternal = _callback;
        }

        // 인스펙터에서 수정 시 비주얼 즉시 반영 (에디터 편의용)
        private void OnValidate()
        {
            UpdateVisual();
        }
    }
}
