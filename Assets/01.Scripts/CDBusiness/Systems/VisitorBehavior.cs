using UnityEngine;
using CD.Core;
using System.Linq;
using Cysharp.Threading.Tasks;

/// <summary>
/// 방문객 NPC의 단순 행동 로직
/// </summary>
public class VisitorBehavior : MonoBehaviour
{
    private Vector3 m_GatePos;
    private bool m_IsProcessing = false;

    public void Init(Vector3 _gatePos)
    {
        m_GatePos = _gatePos;
        ExecuteVisitSequence().Forget();
    }

    private async UniTaskVoid ExecuteVisitSequence()
    {
        // 1. 마을 구경 (랜덤한 건물 방문)
        var buildings = Object.FindObjectsByType<BuildingObject>(FindObjectsSortMode.None)
            .Where(b => !b.IsPreview && b.BuildingData?.SettingData != null)
            .ToList();

        if (buildings.Count > 0)
        {
            var target = buildings[Random.Range(0, buildings.Count)];
            
            // 건물로 이동 (이동 로직은 임시로 위치 점프, 추후 NavMesh 연동 가능)
            transform.position = target.transform.position;
            await UniTask.Delay(2000); // 이용 중...

            // 2. 서비스 이용료 지불 (외부 골드 유입!)
            long fee = Random.Range(1000, 3000);
            
            // 대장간인 경우 대장장이 타마에게 직접 지급 시도
            if (target.BuildingData.SettingData.InteractionType == BuildingInteractionType.Work)
            {
                var blacksmith = Object.FindObjectsByType<TamaObject>(FindObjectsSortMode.None)
                    .FirstOrDefault(t => t.Data.JobType == JobType.Blacksmith && 
                                       Vector3.Distance(t.transform.position, target.transform.position) < 3.0f);

                if (blacksmith != null)
                {
                    blacksmith.Data.AddGold(fee);
                    CDLogger.Log($"[방문객] 대장장이 {blacksmith.Data.Name}에게 강화 수수료 {fee} Gold를 지불했습니다.", CDLogType.Gameplay);
                }
                else
                {
                    DataManager.Instance.PlayerData.AddGold(fee); // 대장장이가 없으면 마을 금고로
                }
            }
            else
            {
                DataManager.Instance.PlayerData.AddGold(fee); // 일반 시설은 마을 금고로
            }
        }

        // 3. 퇴장
        transform.position = m_GatePos;
        await UniTask.Delay(500);
        VisitorManager.Instance.RemoveVisitor(gameObject);
    }
}
