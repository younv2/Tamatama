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
                // 1. 랜덤 목표 위치 결정 (맵 범위 내)
                m_TargetPos = new Vector2(Random.Range(-5f, 5f), Random.Range(-5f, 5f));

                // 2. 이동
                while (Vector2.Distance(transform.position, m_TargetPos) > 0.1f)
                {
                    transform.position = Vector2.MoveTowards(transform.position, m_TargetPos, m_MoveSpeed * Time.deltaTime);
                    await UniTask.Yield(PlayerLoopTiming.Update, _token);
                }

                // 3. 목적지 도착 후 대기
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
