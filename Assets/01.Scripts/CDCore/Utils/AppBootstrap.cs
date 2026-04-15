using Cysharp.Threading.Tasks;
using System;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace CD.Core
{
    public class AppBootstrap : MonoBehaviour
    {
        [SerializeField] private Canvas m_SplashCanvas;
        [SerializeField] private Image m_SplashImg;
        private CanvasGroup m_CanvasGroup;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        async void Start()
        {
            DontDestroyOnLoad(this);
            GameObject.DontDestroyOnLoad(m_SplashCanvas);
            m_CanvasGroup = m_SplashCanvas.GetComponent<CanvasGroup>();
            await ShowSplash();

        }
        private async UniTask ShowSplash()
        {
            m_SplashCanvas.gameObject.SetActive(true);
            await Fade(0f, 1f, 1.0f);

            await UniTask.Delay(TimeSpan.FromSeconds(1.0f));

            await ImgFade(1f, 0f, 1.0f);

            await SceneLoader.Instance.LoadSceneAsync("01.Title");

            await Fade(1f, 0f, 0.5f);

            m_SplashCanvas.gameObject.SetActive(false);
            Destroy(m_SplashCanvas.gameObject);
            Destroy(this.gameObject);
        }

        private async UniTask ImgFade(float startAlpha, float endAlpha, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
                m_SplashImg.color = new Color(1,1,1,alpha);
                await UniTask.Yield(PlayerLoopTiming.Update);
            }
            m_SplashImg.color = new Color(1,1,1,endAlpha);
        }
        // 중복되는 페이드 로직을 함수로 분리하면 깔끔합니다.
        private async UniTask Fade(float startAlpha, float endAlpha, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
                m_CanvasGroup.alpha = alpha;
                await UniTask.Yield(PlayerLoopTiming.Update);
            }
            m_CanvasGroup.alpha = endAlpha;
        }
    }

}
