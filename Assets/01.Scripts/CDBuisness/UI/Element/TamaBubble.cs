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

    [Header("[Settings]")]
    [SerializeField] private Vector2 m_Padding = new Vector2(0.8f, 0.6f);
    [SerializeField] private Vector2 m_MinSize = new Vector2(1.2f, 1.0f);
    [SerializeField] private float m_MaxWidth = 4.0f; // 텍스트 최대 너비 제한 (줄바꿈 기준)
    [SerializeField] private float m_BaseScale = 1.0f;
    [SerializeField] private bool m_KeepConstantSize = true;

    private CancellationTokenSource m_Cts;
    private Camera m_MainCam;

    private void Awake()
    {
        m_MainCam = Camera.main;
        gameObject.SetActive(false);
        
        if (m_Background != null) m_Background.drawMode = SpriteDrawMode.Sliced;
        
        // TMP 설정 강제 (줄바꿈 활성화)
        if (m_Text != null)
        {
            m_Text.enableWordWrapping = true;
            // m_Text.width는 읽기 전용이므로 rectTransform을 통해 설정합니다.
            var rt = m_Text.rectTransform;
            if (rt != null)
            {
                rt.sizeDelta = new Vector2(m_MaxWidth, rt.sizeDelta.y);
            }
            m_Text.alignment = TMPro.TextAlignmentOptions.Center;
        }
    }

    private void Update()
    {
        if (m_MainCam == null) return;

        float zoomRatio = m_MainCam.orthographicSize / 5.0f;
        float finalScale = m_BaseScale * zoomRatio;

        if (m_KeepConstantSize)
        {
            if (transform.parent != null && transform.parent.lossyScale.x < 0)
                transform.localScale = new Vector3(-finalScale, finalScale, 1f);
            else
                transform.localScale = new Vector3(finalScale, finalScale, 1f);
        }
    }

    public void ShowIcon(Sprite _icon, float _duration = 2.0f)
    {
        if (this == null) return;

        m_Icon.gameObject.SetActive(true);
        m_Text.gameObject.SetActive(false);
        m_Icon.sprite = _icon;

        if (m_Background != null) m_Background.size = new Vector2(1.2f, 1.2f);

        PlayAsync(_duration).Forget();
    }

    public void ShowText(string _message, float _duration = 2.5f)
    {
        if (this == null) return;

        m_Icon.gameObject.SetActive(false);
        m_Text.gameObject.SetActive(true);
        m_Text.text = _message;

        AdjustBackgroundSizeToText();
        PlayAsync(_duration).Forget();
    }

    private void AdjustBackgroundSizeToText()
    {
        if (m_Background == null || m_Text == null) return;

        m_Text.ForceMeshUpdate(); 
        
        // TMP 텍스트가 실제로 차지하는 렌더링 영역 크기
        Vector2 renderSize = m_Text.GetRenderedValues(false);
        
        float finalWidth = Mathf.Max(m_MinSize.x, renderSize.x + m_Padding.x);
        float finalHeight = Mathf.Max(m_MinSize.y, renderSize.y + m_Padding.y);
        
        m_Background.size = new Vector2(finalWidth, finalHeight);
        m_Text.transform.localPosition = new Vector3(0, 0.05f, 0); 
    }

    private async UniTaskVoid PlayAsync(float _duration)
    {
        m_Cts?.Cancel();
        m_Cts = new CancellationTokenSource();
        var token = m_Cts.Token;

        if (this == null || gameObject == null) return;
        gameObject.SetActive(true);
        SetAlpha(1f);

        try
        {
            await UniTask.Delay((int)(_duration * 1000), cancellationToken: token);

            float fadeTime = 0.5f;
            float elapsed = 0f;
            while (elapsed < fadeTime)
            {
                if (this == null) return; 
                elapsed += Time.deltaTime;
                SetAlpha(1f - (elapsed / fadeTime));
                await UniTask.Yield(token);
            }
        }
        catch (System.OperationCanceledException) { }
        finally
        {
            if (this != null && gameObject != null)
            {
                gameObject.SetActive(false);
            }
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
