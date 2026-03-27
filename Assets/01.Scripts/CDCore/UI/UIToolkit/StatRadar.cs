using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

namespace CD.Core.UIToolkit
{
    /// <summary>
    /// UI Toolkit 전용 스탯 레이더 차트 (6각형)
    /// </summary>
    public class StatRadar : VisualElement
    {
        public new class UxmlFactory : UxmlFactory<StatRadar, UxmlTraits> { }

        private float[] m_Stats = new float[6] { 0.5f, 0.5f, 0.5f, 0.5f, 0.5f, 0.5f };
        private readonly Color m_FillColor = new Color(0.4f, 0.7f, 1f, 0.5f);
        private readonly Color m_LineColor = new Color(0.2f, 0.4f, 0.8f, 1f);
        private readonly Color m_GridColor = new Color(1f, 1f, 1f, 0.1f);

        public StatRadar()
        {
            generateVisualContent += OnGenerateVisualContent;
        }

        public void SetStats(float[] _normalizedStats)
        {
            if (_normalizedStats.Length != 6) return;
            m_Stats = _normalizedStats;
            MarkDirtyImplementation(); // 다시 그리기 요청
        }

        private void OnGenerateVisualContent(MeshGenerationContext _mgc)
        {
            var painter = _mgc.painter2D;
            float width = contentRect.width;
            float height = contentRect.height;
            float radius = Mathf.Min(width, height) * 0.4f;
            Vector2 center = new Vector2(width / 2f, height / 2f);

            // 1. 그리드 그리기 (배경 6각형들)
            painter.strokeColor = m_GridColor;
            painter.lineWidth = 1f;
            for (int i = 1; i <= 4; i++)
            {
                DrawPolygon(painter, center, radius * (i / 4f), 6);
            }

            // 2. 실제 스탯 영역 그리기
            painter.BeginPath();
            painter.fillColor = m_FillColor;
            painter.strokeColor = m_LineColor;
            painter.lineWidth = 3f;

            for (int i = 0; i < 6; i++)
            {
                float angle = (i * 60f - 90f) * Mathf.Deg2Rad;
                float r = radius * m_Stats[i];
                Vector2 pos = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * r;

                if (i == 0) painter.MoveTo(pos);
                else painter.LineTo(pos);
            }
            painter.ClosePath();
            painter.Fill();
            painter.Stroke();
        }

        private void DrawPolygon(Painter2D _painter, Vector2 _center, float _radius, int _sides)
        {
            _painter.BeginPath();
            for (int i = 0; i < _sides; i++)
            {
                float angle = (i * (360f / _sides) - 90f) * Mathf.Deg2Rad;
                Vector2 pos = _center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * _radius;
                if (i == 0) _painter.MoveTo(pos);
                else _painter.LineTo(pos);
            }
            _painter.ClosePath();
            _painter.Stroke();
        }
    }
}
