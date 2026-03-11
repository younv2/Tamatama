/*
    SoundManager v0.1
    기능: 
        - 사운드 볼륨 제어 및 리소스 로드 관리
        - BGM 크로스페이드 재생 (중복 호출 방지)
        - SFX 오브젝트 풀링 재생 및 비동기 처리 보완
    Todo: 
*/

using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using UnityEngine.Audio;

namespace CD.Core
{
    public enum SoundType 
    { 
        Master,
        BGM,
        FX
    }

    public class SoundManager : MonoSingleton<SoundManager>, IInitializable
    {
        [SerializeField] private AudioMixer m_MainMixer;
        [Space]
        [SerializeField] private AudioSource m_BgmA;
        [SerializeField] private AudioSource m_BgmB;
        private bool m_IsUsingA = true;
        private CancellationTokenSource m_BgmCts;

        [SerializeField] private Transform m_SfxContainer;
        [SerializeField] private AudioSource m_SfxPrefab;

        private SimpleObjectPool<AudioSource> m_SfxPool;

        public bool IsInit { get; private set; }

        public UniTask InitAsync()
        {
            m_SfxPool = new SimpleObjectPool<AudioSource>();
            m_SfxPool.Init(m_SfxPrefab, m_SfxContainer, 10, 30);

            IsInit = true;
            return UniTask.CompletedTask;
        }

        public void SetVolume(SoundType _type, float _volume)
        {
            string parameterName = _type.ToString();
            float db = (_volume <= 0.0001f) ? -80f : Mathf.Log10(_volume) * 20f;
            m_MainMixer.SetFloat(parameterName, db);
        }

        #region BGM Logic (Cross-Fade)
        public async UniTask PlayBgm(string _path, float _fadeTime = 1.0f, CancellationToken _token = default)
        {
            // 이전 진행 중인 페이드가 있다면 취소
            m_BgmCts?.Cancel();
            m_BgmCts?.Dispose();
            m_BgmCts = CancellationTokenSource.CreateLinkedTokenSource(_token, this.GetCancellationTokenOnDestroy());

            AudioClip clip = await ResourcesSystem.Instance.LoadResourceAsync<AudioClip>(_path);
            if (clip == null) return;

            AudioSource currentSource = m_IsUsingA ? m_BgmA : m_BgmB;
            AudioSource targetSource = m_IsUsingA ? m_BgmB : m_BgmA;
            m_IsUsingA = !m_IsUsingA;

            targetSource.clip = clip;
            targetSource.volume = 0f;
            targetSource.Play();

            float timer = 0f;
            try
            {
                while (timer < _fadeTime)
                {
                    m_BgmCts.Token.ThrowIfCancellationRequested();

                    timer += Time.deltaTime;
                    float progress = timer / _fadeTime;

                    targetSource.volume = progress;
                    currentSource.volume = 1f - progress;

                    await UniTask.Yield();
                }

                targetSource.volume = 1f;
                currentSource.Stop();
                currentSource.volume = 0f;
            }
            catch (System.OperationCanceledException)
            {
                // 페이드 취소 시 즉시 볼륨 정리 (선택 사항: 타겟 볼륨을 강제로 맞출 수도 있음)
                CDLogger.Log($"BGM Crossfade Canceled: {clip.name}", CDLogType.Audio);
            }
        }
        #endregion

        #region SFX Logic
        public void PlaySfx(string _path) => PlaySfxAsync(_path, this.GetCancellationTokenOnDestroy()).Forget();

        private async UniTask PlaySfxAsync(string _path, CancellationToken _token)
        {
            AudioClip clip = await ResourcesSystem.Instance.LoadResourceAsync<AudioClip>(_path);
            if (clip == null) return;

            AudioSource source = m_SfxPool.Get();
            source.clip = clip;
            source.Play();

            try
            {
                // 클립 재생 시간만큼 대기 (중간에 취소되면 리소스 해제 보장)
                await UniTask.Delay((int)(clip.length * 1000), cancellationToken: _token);
            }
            finally
            {
                if (source != null)
                    m_SfxPool.Release(source);
            }
        }
        #endregion

        protected override void OnDestroy()
        {
            m_BgmCts?.Cancel();
            m_BgmCts?.Dispose();
            base.OnDestroy();
        }
    }
}
