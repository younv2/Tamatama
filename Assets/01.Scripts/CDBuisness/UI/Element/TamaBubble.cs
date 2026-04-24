using UnityEngine;
using CD.Core;
using Cysharp.Threading.Tasks;
using System.Threading;

/// <summary>
/// 타마 머리 위에 뜨는 말풍선 및 아이콘 제어 컴포넌트
/// </summary>
public class TamaBubble : MonoBehaviour
{
    [SerializeField] private SpriteRenderer m_Background;
    [SerializeField] private SpriteRenderer m_Icon;
    [SerializeField] private TextWorld m_Text;

    private CancellationTokenSource m_Cts;

    private void Awake()
    {
        // 초기에는 숨김
        gameObject.SetActive(false);
    }

    /// <summary>
    /// 아이콘 형태의 말풍선을 띄웁니다.
    /// </summary>
    public void ShowIcon(Sprite _icon, float _duration = 2.0f)
    {
        m_Icon.gameObject.SetActive(true);
        m_Text.gameObject.SetActive(false);
        m_Icon.sprite = _icon;

        PlayAsync(_duration).Forget();
    }

    /// <summary>
    /// 텍스트 형태의 말풍선을 띄웁니다.
    /// </summary>
    public void ShowText(string _message, float _duration = 2.5f)
    {
        m_Icon.gameObject.SetActive(false);
        m_Text.gameObject.SetActive(true);
        m_Text.text = _message;

        PlayAsync(_duration).Forget();
    }

    private async UniTaskVoid PlayAsync(float _duration)
    {
        m_Cts?.Cancel();
        m_Cts = new CancellationTokenSource();
        var token = m_Cts.Token;

        gameObject.SetActive(true);
        SetAlpha(1f);

        try
        {
            // 1. 유지 시간 동안 대기
            await UniTask.Delay((int)(_duration * 1000), cancellationToken: token);

            // 2. 페이드 아웃 연출
            float fadeTime = 0.5f;
            float elapsed = 0f;
            while (elapsed < fadeTime)
            {
                elapsed += Time.deltaTime;
                SetAlpha(1f - (elapsed / fadeTime));
                await UniTask.Yield(token);
            }
        }
        catch (System.OperationCanceledException) { }
        finally
        {
            gameObject.SetActive(false);
        }
    }

    private void SetAlpha(float _alpha)
    {
        if (m_Background != null)
        {
            Color c = m_Background.color;
            c.a = _alpha;
            m_Background.color = c;
        }

        if (m_Icon != null)
        {
            Color c = m_Icon.color;
            c.a = _alpha;
            m_Icon.color = c;
        }

        if (m_Text != null)
        {
            Color c = m_Text.color;
            c.a = _alpha;
            m_Text.color = c;
        }
    }

    private void OnDestroy()
    {
        m_Cts?.Cancel();
        m_Cts?.Dispose();
    }
}
