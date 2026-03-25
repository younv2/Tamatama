using CD.Core;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

namespace CD.Core.UGUI
{
    public class FadeHandler
    {
        private CanvasGroup m_FadeCanvasGroup;
        private CancellationTokenSource m_FadeCts;

        public void InitFade()
        {
            if (!UIManager.Instance.TryGetCanvasRoot(CanvasType.Fade, out var root))
                return;

            GameObject fadeGroupGo = new GameObject("FadeGroup");
            fadeGroupGo.transform.SetParent(root, false);

            m_FadeCanvasGroup = fadeGroupGo.AddComponent<CanvasGroup>();
            m_FadeCanvasGroup.alpha = 0;
            m_FadeCanvasGroup.blocksRaycasts = false;

            RectTransform groupRect = fadeGroupGo.AddComponent<RectTransform>();
            groupRect.anchorMin = Vector2.zero;
            groupRect.anchorMax = Vector2.one;
            groupRect.offsetMin = Vector2.zero;
            groupRect.offsetMax = Vector2.zero;

            GameObject fadeImageGo = new GameObject("FadeImage");
            fadeImageGo.transform.SetParent(fadeGroupGo.transform, false);

            var image = fadeImageGo.AddComponent<Image>();
            image.color = Color.black;
            image.raycastTarget = true;

            RectTransform imgRect = fadeImageGo.GetComponent<RectTransform>();
            imgRect.anchorMin = Vector2.zero;
            imgRect.anchorMax = Vector2.one;
            imgRect.offsetMin = Vector2.zero;
            imgRect.offsetMax = Vector2.zero;
        }
        public async UniTask ShowFadeIn(float _duration = 1f, CancellationToken _externalToken = default)
        {
            if (m_FadeCts != null) return;

            if (m_FadeCanvasGroup == null)
                return;
            ClearCts();
            m_FadeCts = new CancellationTokenSource();

            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(m_FadeCts.Token, _externalToken);

            try
            {
                await CoFade(1f, 0f, _duration, linkedCts.Token);
            }
            finally
            {
                ClearCts();
                m_FadeCanvasGroup.blocksRaycasts = false;
            }
        }

        public async UniTask ShowFadeOut(float _duration = 1f, CancellationToken _externalToken = default)
        {
            if (m_FadeCts != null) return;
            if (m_FadeCanvasGroup == null)
                return;
            m_FadeCts = new CancellationTokenSource();

            m_FadeCanvasGroup.blocksRaycasts = true;

            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(m_FadeCts.Token, _externalToken);
            try
            {
                await CoFade(0f, 1f, _duration, linkedCts.Token);
            }
            finally
            {
                ClearCts();
            }
        }
        public async UniTask ShowFadeInOut(float _inDuration = 1f, float _outDuration = 1f, float _delay = 0f, CancellationToken _token = default)
        {
            await ShowFadeOut(_outDuration, _token);

            if (_delay > 0)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(_delay), cancellationToken: _token);
            }

            await ShowFadeIn(_inDuration, _token);
        }
        private async UniTask CoFade(float _start, float _end, float _duration, CancellationToken _token)
        {
            float elapsed = 0f;

            if (_duration <= 0)
            {
                m_FadeCanvasGroup.alpha = _end;
                return;
            }

            while (elapsed < _duration)
            {
                elapsed += Time.deltaTime;
                float percent = elapsed / _duration;

                m_FadeCanvasGroup.alpha = Mathf.Lerp(_start, _end, percent);

                await UniTask.Yield(_token);
            }

            m_FadeCanvasGroup.alpha = _end;
        }

        private void ClearCts()
        {
            m_FadeCts?.Cancel();
            m_FadeCts?.Dispose();
            m_FadeCts = null;
        }
    }
}