using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(CanvasRenderer))]
public class RadarChart : MaskableGraphic // 클래스 이름도 Stat에서 Element로 변경했습니다.
{
    [Header("Data Settings")]
    public float[] Elements = new float[] { 0.8f, 0.7f, 0.5f, 0.6f, 0.9f, 0.4f }; // Stats -> Elements
    public float ChartSize = 100f;

    [Header("Style Settings")]
    public Color FillColor = new Color(0.2f, 0.5f, 0.9f, 0.6f);
    public Color GridColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
    public int GridLevels = 4;
    public float LineThickness = 2f;

    protected override void OnPopulateMesh(VertexHelper _vh) // 매개변수에 _ 추가
    {
        _vh.Clear();

        int elementCount = Elements.Length;
        if (elementCount < 3) return;

        // 1. 배경 그리드(선) 먼저 그리기
        DrawGrid(_vh, elementCount);

        // 2. 데이터 면(폴리곤) 그리기
        DrawFill(_vh, elementCount);
    }

    private void DrawGrid(VertexHelper _vh, int _elementCount) // 매개변수에 _ 추가
    {
        // 1-1. 중앙에서 뻗어나가는 축 선 그리기
        for (int i = 0; i < _elementCount; i++)
        {
            float angle = (i * 360f / _elementCount + 90f) * Mathf.Deg2Rad;
            Vector2 endPos = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * ChartSize;
            DrawLine(_vh, Vector2.zero, endPos, GridColor, LineThickness);
        }

        // 1-2. 거미줄 모양 동심원 그리기
        for (int level = 1; level <= GridLevels; level++)
        {
            float currentRadius = ChartSize * ((float)level / GridLevels);

            for (int i = 0; i < _elementCount; i++)
            {
                int next = (i + 1) % _elementCount;
                float angle1 = (i * 360f / _elementCount + 90f) * Mathf.Deg2Rad;
                float angle2 = (next * 360f / _elementCount + 90f) * Mathf.Deg2Rad;

                Vector2 pos1 = new Vector2(Mathf.Cos(angle1), Mathf.Sin(angle1)) * currentRadius;
                Vector2 pos2 = new Vector2(Mathf.Cos(angle2), Mathf.Sin(angle2)) * currentRadius;

                DrawLine(_vh, pos1, pos2, GridColor, LineThickness);
            }
        }
    }

    private void DrawFill(VertexHelper _vh, int _elementCount) // 매개변수에 _ 추가
    {
        int startIndex = _vh.currentVertCount;

        // 중심점
        UIVertex center = UIVertex.simpleVert;
        center.color = FillColor;
        center.position = Vector3.zero;
        _vh.AddVert(center);

        // 꼭짓점들
        for (int i = 0; i < _elementCount; i++)
        {
            float angle = (i * 360f / _elementCount + 90f) * Mathf.Deg2Rad;
            float r = (Elements != null && i < Elements.Length) ? Elements[i] * ChartSize : 0f;

            UIVertex vert = UIVertex.simpleVert;
            vert.color = FillColor;
            vert.position = new Vector3(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r);
            _vh.AddVert(vert);
        }

        // 면 채우기
        for (int i = 1; i <= _elementCount; i++)
        {
            int current = i;
            int next = (i % _elementCount) + 1;
            _vh.AddTriangle(startIndex + 0, startIndex + next, startIndex + current);
        }
    }

    // 선을 그려주는 헬퍼 함수 (매개변수 모두 _ 적용)
    private void DrawLine(VertexHelper _vh, Vector2 _start, Vector2 _end, Color _color, float _thickness)
    {
        Vector2 perpendicular = new Vector2(_start.y - _end.y, _end.x - _start.x).normalized * (_thickness / 2f);

        UIVertex v = UIVertex.simpleVert;
        v.color = _color;

        int startIndex = _vh.currentVertCount;

        v.position = _start - perpendicular; _vh.AddVert(v);
        v.position = _start + perpendicular; _vh.AddVert(v);
        v.position = _end + perpendicular; _vh.AddVert(v);
        v.position = _end - perpendicular; _vh.AddVert(v);

        _vh.AddTriangle(startIndex + 0, startIndex + 1, startIndex + 2);
        _vh.AddTriangle(startIndex + 2, startIndex + 3, startIndex + 0);
    }

    // 외부에서 데이터를 갱신할 때 사용하는 함수 (규칙 적용)
    public void UpdateElements(float[] _newElements)
    {
        Elements = _newElements;
        SetVerticesDirty();
    }
    public void UpdateGridLevels(int _level)
    {
        GridLevels = _level;
        SetVerticesDirty();
    }
    public void UpdateChartSize(float _newSize)
    {
        ChartSize = _newSize;
        SetVerticesDirty();
    }

    protected override void OnValidate()
    {
        base.OnValidate();
        SetVerticesDirty();
    }
}