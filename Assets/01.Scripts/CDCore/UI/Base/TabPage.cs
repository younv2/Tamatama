using System;
using UnityEngine;

namespace CD.Core
{
    [Serializable]
    public struct TabPageInfo
    {
        public CDToggleButton Toggle;
        public TabPage PageObject;

        public TabPageInfo(CDToggleButton _toggleButton, TabPage _tabPage)
        {
            Toggle = _toggleButton;
            PageObject = _tabPage;
        }
    }
    public class TabPage : BaseUI
    {
        protected BasePageController m_PageController;
        public void SetParentController(BasePageController _controller)
        {
            m_PageController = _controller;
        }

        // BaseUI implements
        public override void OnInit() { }
        public override void UpdateUI() { }

        public virtual void OnInit(int _prevPageIndex, int _myPageIndex)
        {
        }
        public virtual bool OnBeforeChange(int _nextPageIndex)
        {
            return true;
        }
        public virtual void SetActive(bool _flag)
        {
            if (_flag) Show();
            else Hide();
        }
    }
}
