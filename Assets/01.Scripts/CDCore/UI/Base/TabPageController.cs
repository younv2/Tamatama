using System;
using System.Collections.Generic;
using UnityEngine;

namespace CD.Core
{
    /// <summary>
    /// 탭 페이지 컨트롤러
    /// 기능: 별도의 Group 컴포넌트 없이 TabPageInfo 리스트를 통해 버튼-페이지를 직접 관리
    /// </summary>
    public class TabPageController : BasePageController
    {
        [SerializeField] private List<TabPageInfo> m_TabPageInfo;

        // 하위 호환성을 위해 Action 타입 유지
        public new Action<TabPageController, TabPage, TabPage> OnPageChangedAfterCallBack;
        public new Action<TabPageController, TabPage, TabPage> OnPageChangedCallback;

        public IReadOnlyList<TabPageInfo> TabPageInfos => m_TabPageInfo;

        protected override void Awake()
        {
            // 1. TabPageInfo로부터 BasePageController의 m_Pages 리스트 빌드
            m_Pages.Clear();
            foreach (var info in m_TabPageInfo)
            {
                if (info.PageObject != null) m_Pages.Add(info.PageObject);
            }

            // 2. 기본 페이지 초기화 수행
            base.Awake();

            // 3. 각 버튼에 직접 클릭 이벤트 연결 (CDToggleButtonGroup이 하던 역할 흡수)
            for (int i = 0; i < m_TabPageInfo.Count; i++)
            {
                int index = i; // 클로저용
                var toggle = m_TabPageInfo[i].Toggle;
                if (toggle != null)
                {
                    toggle.AutoToggle = false;
                    toggle.AddOnClickCallback((_) => SetPage(index));
                    toggle.SetIsOn(false);
                }
            }
        }

        private void Start()
        {
            // 시작 시 0번 페이지 활성화 (이미 선택된 버튼이 있다면 그것으로)
            int defaultIndex = 0;
            for (int i = 0; i < m_TabPageInfo.Count; i++)
            {
                if (m_TabPageInfo[i].Toggle != null && m_TabPageInfo[i].Toggle.IsOn)
                {
                    defaultIndex = i;
                    break;
                }
            }
            
            if (m_TabPageInfo.Count > 0)
            {
                SetPage(defaultIndex);
            }
        }

        public override void SetPage(int _index)
        {
            if (m_PageIndex == _index) return;
            if (_index < 0 || _index >= m_TabPageInfo.Count) return;

            TabPage prevPage = CurrentPage;
            TabPage nextPage = m_TabPageInfo[_index].PageObject;

            // 페이지 변경 전 체크
            if (prevPage != null && !prevPage.OnBeforeChange(_index)) return;

            // 콜백 호출
            OnPageChangedCallback?.Invoke(this, prevPage, nextPage);
            base.OnPageChangedCallback?.Invoke(this, prevPage, nextPage);

            // 이전 페이지 및 버튼 끄기
            if (m_PageIndex != -1 && m_PageIndex < m_TabPageInfo.Count)
            {
                var prevToggle = m_TabPageInfo[m_PageIndex].Toggle;
                if (prevToggle != null) prevToggle.SetIsOn(false);
                if (prevPage != null) prevPage.SetActive(false);
            }

            m_PageIndex = _index;

            // 새 페이지 및 버튼 켜기
            var nextToggle = m_TabPageInfo[m_PageIndex].Toggle;
            if (nextToggle != null) nextToggle.SetIsOn(true);
            if (nextPage != null) nextPage.SetActive(true);

            // 완료 콜백 호출
            OnPageChangedAfterCallBack?.Invoke(this, prevPage, nextPage);
            base.OnPageChangedAfterCallBack?.Invoke(this, prevPage, nextPage);
        }
    }
}
