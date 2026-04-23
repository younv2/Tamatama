using CD.Core;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // TextMeshPro를 쓰신다면 TMPro로 변경해주세요!

[ExecuteAlways]
[RequireComponent(typeof(CanvasRenderer))]
public class RadarChart : MaskableGraphic
{
    [Header("Data Settings")]
    public float[] Elements = new float[] { 0.8f, 0.7f, 0.5f, 0.6f, 0.9f, 0.4f };
    public float ChartSize = 100f;

    [Header("Style Settings")]
    public Color FillColor = new Color(0.2f, 0.5f, 0.9f, 0.6f);
    public Color GridColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
    public int GridLevels = 4;
    public float LineThickness = 2f;

    [Header("Label Settings")]
    [SerializeField]private TextUI LabelPrefab;
    public float LabelOffset = 30f; 

    private SimpleObjectPool<TextUI> m_LabelPool = new();
    private string[] m_ElementNames;
    private List<TextUI> m_SpawnedLabels = new();

    protected override void OnPopulateMesh(VertexHelper _vh)
    {
        _vh.Clear();

        int elementCount = Elements.Length;
        if (elementCount < 3) return;

        DrawGrid(_vh, elementCount);
        DrawFill(_vh, elementCount);
    }
    private void DrawGrid(VertexHelper _vh, int _elementCount)
    {
        for (int i = 0; i < _elementCount; i++)
        {
            float angle = (i * 360f / _elementCount + 90f) * Mathf.Deg2Rad;
            Vector2 endPos = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * ChartSize;
            DrawLine(_vh, Vector2.zero, endPos, GridColor, LineThickness);
        }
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

    private void DrawFill(VertexHelper _vh, int _elementCount)
    {
        int startIndex = _vh.currentVertCount;
        UIVertex center = UIVertex.simpleVert;
        center.color = FillColor;
        center.position = Vector3.zero;
        _vh.AddVert(center);

        for (int i = 0; i < _elementCount; i++)
        {
            float angle = (i * 360f / _elementCount + 90f) * Mathf.Deg2Rad;
            float r = (Elements != null && i < Elements.Length) ? Elements[i] * ChartSize : 0f;
            UIVertex vert = UIVertex.simpleVert;
            vert.color = FillColor;
            vert.position = new Vector3(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r);
            _vh.AddVert(vert);
        }

        for (int i = 1; i <= _elementCount; i++)
        {
            int current = i;
            int next = (i % _elementCount) + 1;
            _vh.AddTriangle(startIndex + 0, startIndex + next, startIndex + current);
        }
    }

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
    public void UpdateElements(float[] _newElements, string[] _elementNames)
    {
        if (!Application.isPlaying) return;

        Elements = _newElements;
        m_ElementNames = _elementNames;

        // 1. 차트 메쉬 새로 그리기
        SetVerticesDirty();

        // 2. 텍스트 라벨 배치 및 갱신
        UpdateLabels();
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
    private void UpdateLabels()
    {
        if (LabelPrefab == null || m_ElementNames == null) return;

        m_LabelPool.Init(LabelPrefab, gameObject.transform);

        int count = Elements.Length;

        
        for (int i = 0; i < count; i++)
        {
            if (i >= m_SpawnedLabels.Count)
            {
                TextUI newLabel = m_LabelPool.Get();
                m_SpawnedLabels.Add(newLabel);
            }

            TextUI labelObj = m_SpawnedLabels[i];
            labelObj.gameObject.SetActive(true);

            if (labelObj != null && i < m_ElementNames.Length)
            {
                labelObj.text = m_ElementNames[i];
            }

            float angle = (i * 360f / count + 90f) * Mathf.Deg2Rad;
            float finalRadius = ChartSize + LabelOffset;

            RectTransform rect = labelObj.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * finalRadius;
        }

        for (int i = m_SpawnedLabels.Count - 1; i >= count; i--)
        {
            m_LabelPool.Release(m_SpawnedLabels[i]);

            m_SpawnedLabels.RemoveAt(i);
        }
    }
    #if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();
        SetVerticesDirty();
        // 주의: OnValidate 안에서는 Instantiate를 호출할 수 없어 라벨 생성은 분리했습니다.
    }
    #endif
}