using UnityEngine;

namespace CD.Core.UGUI
{
    [RequireComponent(typeof(RectTransform))]
    public class UISafeArea : MonoBehaviour
    {
    private RectTransform m_RectTransform;

    private void Awake()
    {
        m_RectTransform = (RectTransform)transform;

        CD.Core.SafeAreaManager.Instance.Register(this);
    }

    private void OnDestroy()
    {
        if (CD.Core.SafeAreaManager.Instance != null)
            CD.Core.SafeAreaManager.Instance.UnRegister(this);
    }

    public void Run(Vector2 _minAnchor, Vector2 _maxAnchor)
    {
        m_RectTransform.anchorMin = _minAnchor;
        m_RectTransform.anchorMax = _maxAnchor;
    }
}
}
