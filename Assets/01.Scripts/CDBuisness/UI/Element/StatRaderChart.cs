using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
[RequireComponent(typeof(CanvasRenderer))]
public class StatRadarChart : MaskableGraphic
{
    public float[] stats = new float[] { 0f, 0f, 0f, 0f, 0f, 0f };
    public float chartSize = 100f;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Color DrawColor = color;
        if (DrawColor.a == 0) DrawColor.a = 1f;

        // 1. 중심점 생성 (Index 0)
        UIVertex center = UIVertex.simpleVert;
        center.color = DrawColor;
        center.position = Vector3.zero;
        vh.AddVert(center);

        // 2. 6개의 꼭짓점 생성 (Index 1~6)
        for (int i = 0; i < 6; i++)
        {
            // 90도를 더해줘야 12시 방향부터 시작합니다.
            float angle = (i * 60f + 90f) * Mathf.Deg2Rad;
            float r = (stats != null && i < stats.Length) ? stats[i] * chartSize : 0f;

            UIVertex vert = UIVertex.simpleVert;
            vert.color = DrawColor;
            // Cos은 X, Sin은 Y
            vert.position = new Vector3(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r);
            vh.AddVert(vert);
        }

        // 3. 삼각형 면 채우기 (중요: 순서 0 -> i+1 -> i)
        // 이 순서가 틀리면 뒷면으로 인식되어 안 보일 수 있습니다.
        for (int i = 1; i <= 6; i++)
        {
            int current = i;
            int next = (i % 6) + 1;
            // 시계 방향: 중심 -> 현재 -> 다음
            vh.AddTriangle(0, next, current);
        }
    }

    // 인스펙터에서 값 수정 시 즉시 반영
    protected override void OnValidate()
    {
        base.OnValidate();
        SetVerticesDirty();
    }
}