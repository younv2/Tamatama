using UnityEngine;
using UnityEngine.UI;

namespace CD.Core.UGUI
{
    [AddComponentMenu("Layout/Polygon Layout Group")]
    public class PolygonLayoutGroup : LayoutGroup
    {
        [Header("Polygon Layout Settings")]
        [Tooltip("중심으로부터 UI가 떨어지는 거리 (반지름)")]
        public float radius = 150f;

        [Tooltip("시작 각도 (90도면 12시 방향부터 시작)")]
        public float angleOffset = 90f;

        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
        }

        public override void CalculateLayoutInputVertical() { }

        public override void SetLayoutHorizontal()
        {
            if (rectChildren.Count == 0) return;

            float angleStep = 360f / rectChildren.Count;

            for (int i = 0; i < rectChildren.Count; i++)
            {
                RectTransform child = rectChildren[i];

                float currentAngle = angleOffset - (i * angleStep);
                float radian = currentAngle * Mathf.Deg2Rad;

                float x = Mathf.Cos(radian) * radius;
                float y = Mathf.Sin(radian) * radius;

                m_Tracker.Add(this, child,
                    DrivenTransformProperties.Anchors |
                    DrivenTransformProperties.AnchoredPosition |
                    DrivenTransformProperties.Pivot);

                child.anchorMin = new Vector2(0.5f, 0.5f);
                child.anchorMax = new Vector2(0.5f, 0.5f);
                child.pivot = new Vector2(0.5f, 0.5f);

                child.anchoredPosition = new Vector2(x, y);
            }
        }

        public override void SetLayoutVertical() { }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            SetDirty();
        }
#endif
    }
}
