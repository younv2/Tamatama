using System;
using System.Collections.Generic;
using UnityEngine;

namespace CD.Core
{
    /// <summary>
    /// 순수 페이지 전환 관리 기능을 담당하는 베이스 클래스
    /// </summary>
    public class BasePageController : MonoBehaviour
    {
        [SerializeField] protected List<TabPage> m_Pages = new();
        
        protected int m_PageIndex = -1;

        // 페이지 변경 후 호출되는 콜백 (컨트롤러, 이전 페이지, 새 페이지)
        public Action<BasePageController, TabPage, TabPage> OnPageChangedAfterCallBack;
        // 페이지 변경 전 호출되는 콜백 (컨트롤러, 이전 페이지, 새 페이지)
        public Action<BasePageController, TabPage, TabPage> OnPageChangedCallback;

        public int PageIndex => m_PageIndex;
        public TabPage CurrentPage => (m_PageIndex >= 0 && m_PageIndex < m_Pages.Count) ? m_Pages[m_PageIndex] : null;

        protected virtual void Awake()
        {
            InitPages();
        }

        protected virtual void InitPages()
        {
            for (int i = 0; i < m_Pages.Count; i++)
            {
                var page = m_Pages[i];
                if (page != null)
                {
                    page.SetParentController(this);
                    page.OnInit(-1, i);
                    page.SetActive(false);
                }
            }
        }

        public virtual void SetPage(int _index)
        {
            if (m_PageIndex == _index) return;
            if (_index < 0 || _index >= m_Pages.Count) return;

            TabPage prevPage = CurrentPage;
            TabPage nextPage = m_Pages[_index];

            if (prevPage != null && !prevPage.OnBeforeChange(_index))
            {
                return;
            }

            OnPageChangedCallback?.Invoke(this, prevPage, nextPage);

            if (prevPage != null) prevPage.SetActive(false);
            
            m_PageIndex = _index;
            
            if (nextPage != null)
            {
                nextPage.SetActive(true);
            }

            OnPageChangedAfterCallBack?.Invoke(this, prevPage, nextPage);
        }

        public virtual void Refresh()
        {
            if (m_PageIndex >= 0 && m_PageIndex < m_Pages.Count)
            {
                m_Pages[m_PageIndex].SetActive(true);
            }
        }
    }
}
