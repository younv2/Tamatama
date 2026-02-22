using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Parallax : MonoBehaviour
{
    private float m_StartPos; // 부모의 시작 위치 (패럴랙스 기준점)
    private float m_ResetPos; // 리셋용 초기 위치
    private float m_ObjectSpacing; // 오브젝트 간격 (한 타일의 너비)
    private bool m_IsOnParallax = false;
    private GameObject m_Target;


    public float ParallaxEffect; // 0 ~ 1 (1에 가까울수록 먼 배경)
    public List<GameObject> Objects = new List<GameObject>();

    private float m_PrevTargetPos;
    private float m_TargetStartPos;
    private float m_AccumulatedRelativeDistance = 0f; //실제 밀려난 거리

    // 초기 상태 저장용 (Reset 기능을 위해 Dictionary로 변경하여 객체별 매핑)
    private Dictionary<GameObject, Vector3> m_OriginalLocalPositions = new Dictionary<GameObject, Vector3>();

    void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        if (m_Target != null)
        {
            m_PrevTargetPos = m_Target.transform.position.x;
            m_TargetStartPos = m_Target.transform.position.x;
        }
        m_StartPos = transform.position.x;
        m_ResetPos = m_StartPos;

        Objects.Sort((a, b) => a.transform.localPosition.x.CompareTo(b.transform.localPosition.x));

        if (Objects.Count > 0)
        {
            if (Objects.Count >= 2)
            {
                m_ObjectSpacing = Mathf.Abs(Objects[1].transform.localPosition.x - Objects[0].transform.localPosition.x);
            }
            else
            {
                var renderer = Objects[0].GetComponent<SpriteRenderer>();
                m_ObjectSpacing = renderer != null ? renderer.bounds.size.x : 0;
            }
        }

        SaveOriginalPositions();
    }
    // [추가] 현재까지 총 몇 칸(Tile)을 이동시켰는지 기록하는 변수
    private int m_CurrentShiftIndex = 0;

    void LateUpdate()
    {
        if (m_Target == null || !m_IsOnParallax || Objects.Count == 0)
            return;

        float currentTargetX = m_Target.transform.position.x;
        float distFromStart = currentTargetX - m_TargetStartPos;

        // 1. 패럴랙스 이동 (카메라 따라가기)
        float parallaxDist = distFromStart * ParallaxEffect;
        Vector3 newPos = transform.position;
        newPos.x = m_StartPos + parallaxDist;
        transform.position = newPos;

        // ---------------------------------------------------------
        // 2. 몇 칸을 이동해야 하는지 계산 (여기가 문제였음)
        // ---------------------------------------------------------

        // (A) 월드 기준 총 이동 거리
        float totalRelativeDist = distFromStart * (1f - ParallaxEffect);

        // (B) [수정] 타일 하나의 '월드 기준' 실제 너비 계산
        // 로컬 너비(25) * 부모 스케일(4) = 실제 월드 너비(100)
        float worldObjectSpacing = m_ObjectSpacing * transform.lossyScale.x;

        // (C) [수정] 월드 거리를 월드 너비로 나누어야 정확한 갯수가 나옴
        // 84 / 100 = 0.84 -> 즉, 1개도 아직 안 옮겨도 됨 (정상)
        int idealShiftIndex = (int)(totalRelativeDist / worldObjectSpacing);

        int diff = idealShiftIndex - m_CurrentShiftIndex;

        if (diff != 0)
        {
            int absDiff = Mathf.Abs(diff);
            bool isRight = diff > 0;

            for (int i = 0; i < absDiff; i++)
            {
                ShiftObject(isRight);
            }

            m_CurrentShiftIndex = idealShiftIndex;
        }
    }
    void ShiftObject(bool isRight)
    {
        if (Objects.Count == 0) return;

        if (isRight)
        {
            // 1. 이동할 타겟 (현재 맨 왼쪽, 리스트 0번)
            GameObject targetObj = Objects[0];

            // 2. 기준점이 될 친구 (현재 맨 오른쪽, 리스트 마지막)
            GameObject referenceObj = Objects[Objects.Count - 1];

            // 3. 위치 재설정: 기준점 위치 + 간격 (오차 원천 차단)
            Vector3 newPos = targetObj.transform.localPosition;
            newPos.x = referenceObj.transform.localPosition.x + m_ObjectSpacing;
            targetObj.transform.localPosition = newPos;

            // 4. 리스트 순서 갱신
            Objects.RemoveAt(0);
            Objects.Add(targetObj);
        }
        else
        {
            // 1. 이동할 타겟 (현재 맨 오른쪽, 리스트 마지막)
            GameObject targetObj = Objects[Objects.Count - 1];

            // 2. 기준점이 될 친구 (현재 맨 왼쪽, 리스트 0번)
            GameObject referenceObj = Objects[0];

            // 3. 위치 재설정: 기준점 위치 - 간격
            Vector3 newPos = targetObj.transform.localPosition;
            newPos.x = referenceObj.transform.localPosition.x - m_ObjectSpacing;
            targetObj.transform.localPosition = newPos;

            // 4. 리스트 순서 갱신
            Objects.RemoveAt(Objects.Count - 1);
            Objects.Insert(0, targetObj);
        }
    }

    void SaveOriginalPositions()
    {
        m_OriginalLocalPositions.Clear();
        foreach (GameObject obj in Objects)
        {
            if (!m_OriginalLocalPositions.ContainsKey(obj))
                m_OriginalLocalPositions.Add(obj, obj.transform.localPosition);
        }
    }

    public void SetUp(GameObject _target, float startXPosition)
    {
        m_Target = _target;
        m_StartPos = startXPosition;
        m_ResetPos = startXPosition;
        m_PrevTargetPos = m_Target.transform.position.x; 

        SaveOriginalPositions();
    }

    public void ResetPosition()
    {
        m_StartPos = m_ResetPos;
        m_PrevTargetPos = m_Target.transform.position.x;
        m_CurrentShiftIndex = 0;
        foreach (var kvp in m_OriginalLocalPositions)
        {
            if (kvp.Key != null)
                kvp.Key.transform.localPosition = kvp.Value;
        }

        Objects = Objects.OrderBy(obj => obj.transform.localPosition.x).ToList();
    }

    public void StartParallax()
    {
        m_IsOnParallax = true;
        if (m_Target != null) m_PrevTargetPos = m_Target.transform.position.x;
    }

    public void StopParallax()
    {
        m_IsOnParallax = false;
    }

    public void UpdateSprite(Sprite sprite)
    {
        foreach (var item in Objects)
        {
            if (item != null)
                item.GetComponent<SpriteRenderer>().sprite = sprite;
        }
    }
}