using System;
using System.Collections.Generic;
using UnityEngine;

namespace CD.Core
{
    /// <summary>
    /// 탭 페이지 컨트롤러
    /// 기능: CDToggleButtonGroup과 연동하여 탭 버튼 클릭 시 해당 페이지(GameObject)를 활성화/비활성화 관리
    /// </summary>
    public class TabPageController : MonoBehaviour
    {
        [SerializeField] private List<TabPageInfo> m_TabPageInfo;

        private CDToggleButtonGroup m_ToggleGroup;
        private int m_PageIndex = -1; // 현재 선택된 페이지 인덱스 (-1은 선택 없음)
        
        // 페이지 변경 후 호출되는 콜백 (컨트롤러, 이전 페이지, 새 페이지)
        public Action<TabPageController, TabPage, TabPage> OnPageChangedAfterCallBack;
        // 페이지 변경 전 호출되는 콜백 (컨트롤러, 이전 페이지, 새 페이지)
        public Action<TabPageController, TabPage, TabPage> OnPageChangedCallback;

        public int PageIndex => m_PageIndex;
        public TabPage CurrentPage => (m_PageIndex >= 0 && m_PageIndex < m_TabPageInfo.Count) ? m_TabPageInfo[m_PageIndex].PageObject : null;
        public IReadOnlyList<TabPageInfo> TabPageInfos => m_TabPageInfo;

        private void Awake()
        {
            // 동일 오브젝트 내의 토글 그룹을 찾아 이벤트 연결
            m_ToggleGroup = GetComponent<CDToggleButtonGroup>();
            if (m_ToggleGroup != null)
            {
                m_ToggleGroup.OnToggleChanged += OnToggleChanged;
            }

            // 모든 페이지 초기화 및 비활성화
            for (int i = 0; i < m_TabPageInfo.Count; i++)
            {
                var info = m_TabPageInfo[i];
                if (info.PageObject != null)
                {
                    info.PageObject.SetParentController(this);
                    info.PageObject.OnInit(-1, i);
                    info.PageObject.SetActive(false);
                }
            }
        }

        private void Start()
        {
            // 시작 시 토글 그룹에 이미 선택된 버튼이 있다면 해당 페이지로 동기화
            if (m_ToggleGroup != null && m_ToggleGroup.SelectedToggle != null)
            {
                OnToggleChanged(null, m_ToggleGroup.SelectedToggle);
            }
            // 아무것도 선택되어 있지 않다면 강제로 0번째 페이지 활성화
            else if (m_TabPageInfo.Count > 0)
            {
                SetPage(0);
            }
        }

        /// <summary>
        /// 토글 그룹의 변경 이벤트를 받아 페이지 전환 수행
        /// </summary>
        private void OnToggleChanged(CDToggleButton _prev, CDToggleButton _next)
        {
            int index = -1;
            for (int i = 0; i < m_TabPageInfo.Count; i++)
            {
                if (m_TabPageInfo[i].Toggle == _next)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                SetPage(index);
            }
        }

        /// <summary>
        /// 특정 인덱스의 페이지로 전환
        /// </summary>
        /// <param name="_index">전환할 페이지 번호</param>
        public void SetPage(int _index)
        {
            // 이미 같은 페이지거나 인덱스 범위를 벗어나면 무시
            if (m_PageIndex == _index) return;
            if (_index < 0 || _index >= m_TabPageInfo.Count) return;

            TabPage prevPage = CurrentPage;
            TabPage nextPage = m_TabPageInfo[_index].PageObject;

            // 페이지 전환 전 체크 (OnBeforeChange에서 false 반환 시 전환 취소)
            if (prevPage != null && !prevPage.OnBeforeChange(_index))
            {
                // 참고: 여기서 토글 상태를 강제로 되돌리는 로직은 재귀 위험이 있어 주의 필요
                return;
            }

            // 변경 시작 알림
            OnPageChangedCallback?.Invoke(this, prevPage, nextPage);

            // 이전 페이지 끄기
            if (prevPage != null) prevPage.SetActive(false);
            
            m_PageIndex = _index;
            
            // 새 페이지 켜기
            if (nextPage != null)
            {
                nextPage.SetActive(true);
            }

            // 코드로 직접 SetPage를 호출했을 경우를 대비해 토글 그룹 상태 동기화
            if (m_ToggleGroup != null && m_ToggleGroup.SelectedToggle != m_TabPageInfo[_index].Toggle)
            {
                m_ToggleGroup.OnClickToggle(m_TabPageInfo[_index].Toggle);
            }

            // 변경 완료 알림
            OnPageChangedAfterCallBack?.Invoke(this, prevPage, nextPage);
        }

        /// <summary>
        /// 현재 페이지를 다시 새로고침(강제 활성화)
        /// </summary>
        public void Refresh()
        {
            if (m_PageIndex >= 0 && m_PageIndex < m_TabPageInfo.Count)
            {
                m_TabPageInfo[m_PageIndex].PageObject.SetActive(true);
            }
        }
    }
}
