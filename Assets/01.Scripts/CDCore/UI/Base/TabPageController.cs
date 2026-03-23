using System;
using System.Collections.Generic;
using UnityEngine;

namespace CD.Core
{
    public class TabPageController : MonoBehaviour
    {
        [SerializeField] private List<TabPageInfo> m_TabPageInfo;

        private CDToggleButtonGroup m_ToggleGroup;
        private int m_PageIndex;
        private Action<TabPageController, TabPage, TabPage> m_OnPageChangedAfterCallBack;
        private Action<TabPageController, TabPage, TabPage> m_OnPageChangedCallback;
        
    }
}