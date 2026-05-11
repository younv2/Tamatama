using System.Collections.Generic;
using UnityEngine;
using CD.Core;
using Cysharp.Threading.Tasks;

/// <summary>
/// 외부 방문객의 유입과 소멸을 관리하는 시스템
/// </summary>
public class VisitorManager : Singleton<VisitorManager>, IInitializable
{
    private bool m_IsInit = false;
    public bool IsInit => m_IsInit;

    [Header("[Settings]")]
    [SerializeField] private float m_SpawnInterval = 30f; // 방문객 유입 간격
    [SerializeField] private int m_MaxVisitors = 5;       // 마을 내 최대 방문객 수

    private List<GameObject> m_ActiveVisitors = new();
    private Vector3 m_GatePosition = new Vector3(5, 3, 0); // 타마 게이트와 동일

    public async UniTask InitAsync()
    {
        m_IsInit = true;
        StartVisitorLoop().Forget();
        await UniTask.CompletedTask;
    }

    private async UniTaskVoid StartVisitorLoop()
    {
        while (true)
        {
            await UniTask.Delay((int)(m_SpawnInterval * 1000));
            
            if (m_ActiveVisitors.Count < m_MaxVisitors)
            {
                SpawnVisitor();
            }
        }
    }

    private void SpawnVisitor()
    {
        // 1. 방문객 오브젝트 생성 (타마 모델을 재활용하거나 전용 NPC 모델 사용)
        // 여기서는 구조 파악을 위해 로그로 대체하거나 임시 오브젝트 생성
        GameObject visitorObj = new GameObject("Visitor_NPC");
        visitorObj.transform.position = m_GatePosition;
        
        // 2. 방문객 컴포넌트 추가
        var behavior = visitorObj.AddComponent<VisitorBehavior>();
        behavior.Init(m_GatePosition);

        m_ActiveVisitors.Add(visitorObj);
        CDLogger.Log("[방문객] 새로운 여행자가 마을에 도착했습니다.", CDLogType.Gameplay);
    }

    public void RemoveVisitor(GameObject _visitor)
    {
        m_ActiveVisitors.Remove(_visitor);
        Object.Destroy(_visitor);
        CDLogger.Log("[방문객] 여행자가 마을을 떠났습니다.", CDLogType.Gameplay);
    }
}
