using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using CD.Core;

namespace CD.Core.UGUI
{
    public class ToastHandler
    {
        private SimpleObjectPool<ToastMessage> m_ToastMessagePool = new();
        private GameObject m_ToastMessagePrefab;

        public void Init()
        {
            ResourcesSystem.Instance.LoadResourceAsync<GameObject>("Prefabs/UI/Element/ToastMessage.prefab").ForgetWithFinishCallback((prefab) =>
            {
                m_ToastMessagePrefab = prefab;
                if (UIManager.Instance.TryGetCanvasRoot(CanvasType.System_Overlay, out var root))
                {
                    m_ToastMessagePool.Init(m_ToastMessagePrefab.GetComponent<ToastMessage>(),root);
                }
            });
        }

        public void ShowToastMsg(string _str, float _duration = 1f, CancellationToken _token = default)
        {
            var toast = m_ToastMessagePool.Get();
            toast.SetText(_str);

            AutoReleaseToast(toast, _duration, _token).Forget();
        }

        private async UniTaskVoid AutoReleaseToast(ToastMessage _toast, float _duration, CancellationToken _token)
        {
            try
            {
                await UniTask.Delay(TimeSpan.FromSeconds(_duration), cancellationToken: _token);

                m_ToastMessagePool.Release(_toast);
            }
            catch (OperationCanceledException)
            {
            }
        }

    }

}
