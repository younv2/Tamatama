using UnityEngine;
using UnityEngine.UIElements;

namespace CD.Core.UIToolkit
{
    /// <summary>
    /// UI Toolkit 기반의 모든 UI 요소의 최상위 클래스
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public abstract class BaseUI_UIT : MonoBehaviour
    {
        protected UIDocument m_UIDocument;
        protected VisualElement m_Root;

        public VisualElement rootVisualElement => m_Root;

        protected virtual void Awake()
        {
            m_UIDocument = GetComponent<UIDocument>();
            m_Root = m_UIDocument.rootVisualElement;
        }

        public virtual void Show()
        {
            m_Root.style.display = DisplayStyle.Flex;
            OnShow();
        }

        public virtual void Hide()
        {
            m_Root.style.display = DisplayStyle.None;
            OnHide();
        }

        protected abstract void OnShow();
        protected abstract void OnHide();
    }
}
