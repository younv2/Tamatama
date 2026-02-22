/*
 SoundManager v0.1

기능
    - 사운드 볼륨 관리
    - SFX 풀링 재생
    - BGM 크로스페이드 재생
 Todo
    -
 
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

    public class SoundData
    {

    }
    public class SoundManager : MonoSingleton<SoundManager>, IInitializable
    {
        [SerializeField] private AudioMixer m_MainMixer;
        [Space]
        [SerializeField] private AudioSource m_BgmA;
        [SerializeField] private AudioSource m_BgmB;
        private bool m_IsUsingA = true;

        [SerializeField] private Transform m_SfxContainer;
        [SerializeField] private AudioSource m_SfxPrefab;

        private SimpleObjectPool<AudioSource> m_SfxPool;

        public bool IsInit  { get; private set; }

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
            AudioClip clip = await ResourcesSystem.Instance.LoadResourceAsync<AudioClip>(_path);
            if (clip == null) return;

            AudioSource currentSource = m_IsUsingA ? m_BgmA : m_BgmB;
            AudioSource targetSource = m_IsUsingA ? m_BgmB : m_BgmA;
            m_IsUsingA = !m_IsUsingA;

            targetSource.clip = clip;
            targetSource.volume = 0f;
            targetSource.Play();

            float timer = 0f;
            while (timer < _fadeTime)
            {
                if (_token.IsCancellationRequested) break;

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
        #endregion

        #region SFX Logic
        public void PlaySfx(string _path) => PlaySfxAsync(_path).Forget();

        private async UniTask PlaySfxAsync(string _path)
        {
            AudioClip clip = await ResourcesSystem.Instance.LoadResourceAsync<AudioClip>(_path);
            if (clip == null) return;

            AudioSource source = m_SfxPool.Get();
            source.clip = clip;
            source.Play();

            await UniTask.Delay((int)(clip.length * 1000));

            if (source != null)
                m_SfxPool.Release(source);
        }

        
        #endregion
    }
}
