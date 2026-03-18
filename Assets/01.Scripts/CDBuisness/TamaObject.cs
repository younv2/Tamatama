using UnityEngine;
using CD.Core;
using Cysharp.Threading.Tasks;
using System.Threading;
using Unity.VisualScripting;

public class TamaObject : MonoBehaviour
{
    private CharacterData m_Data;
    private SpriteRenderer m_Renderer;
    private CancellationTokenSource m_Cts;

    private Vector2 m_TargetPos;
    private float m_MoveSpeed = 2f;

    public void Init(CharacterData _data)
    {
        m_Data = _data;
        m_Renderer = gameObject.GetOrAddComponent<SpriteRenderer>();
        
        // 임시 사각형 스프라이트 생성 및 설정
        m_Renderer.sprite = CreatePlaceholderSprite();
        m_Renderer.color = GetColorByRace(_data.RaceType);
        transform.localScale = Vector3.one * 50f;

        m_Cts = new CancellationTokenSource();
        StartWandering(m_Cts.Token).Forget();
    }

    private Sprite CreatePlaceholderSprite()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
    }

    private Color GetColorByRace(RaceType _race)
    {
        return _race switch
        {
            RaceType.Race_Human => Color.white,
            RaceType.Race_Devil => Color.red,
            RaceType.Race_Golem => Color.gray,
            _ => Color.green
        };
    }

    private async UniTaskVoid StartWandering(CancellationToken _token)
    {
        try
        {
            while (!_token.IsCancellationRequested)
            {
                // 1. 랜덤 목표 위치 결정 (그리드 좌표 기준)
                Vector2Int targetCell = new Vector2Int(Random.Range(-10, 10), Random.Range(-10, 10));

                // 2. 갈 수 있는 곳인지 체크
                if (!GridManager.Instance.IsWalkable(targetCell))
                {
                    await UniTask.Yield(_token);
                    continue; // 다시 위치 잡기
                }

                m_TargetPos = GridManager.Instance.CellToWorld(targetCell);

                // 3. 이동 (간단하게 매 프레임 이동하며, 다음 칸이 막혔는지 체크)
                while (Vector2.Distance(transform.position, m_TargetPos) > 0.1f)
                {
                    // 현재 위치에서 다음 칸이 유효한지 체크 (매우 간단한 장애물 회피 개념)
                    Vector2Int nextCell = GridManager.Instance.WorldToCell(transform.position + (Vector3)(m_TargetPos - (Vector2)transform.position).normalized * 0.5f);
                    
                    if (!GridManager.Instance.IsWalkable(nextCell))
                    {
                        break; // 앞에 막혔으면 포기하고 다시 목적지 잡기
                    }

                    transform.position = Vector2.MoveTowards(transform.position, m_TargetPos, m_MoveSpeed * Time.deltaTime);
                    
                    // 정렬 순서 실시간 갱신 (Y축 기준)
                    m_Renderer.sortingOrder = -Mathf.RoundToInt(transform.position.y * 10);

                    await UniTask.Yield(PlayerLoopTiming.Update, _token);
                }

                // 4. 목적지 도착 후 대기
                await UniTask.Delay(System.TimeSpan.FromSeconds(Random.Range(1f, 3f)), cancellationToken: _token);
            }
        }
        catch (System.OperationCanceledException) { }
    }

    private void OnDestroy()
    {
        m_Cts?.Cancel();
        m_Cts?.Dispose();
    }
}
