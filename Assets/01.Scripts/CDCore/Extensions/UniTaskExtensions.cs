using Cysharp.Threading.Tasks;
using System;

namespace CD.Core
{
    public static class UniTaskExtensions
    {
        public static void ForgetWithFinishCallback(this UniTask task, Action _onComplete = null, bool _forceInvoke = false)
        {
            async UniTaskVoid InternalRun()
            {
                try
                {
                    await task;
                    if (!_forceInvoke)
                        _onComplete?.Invoke();
                }
                catch (OperationCanceledException)
                {
                    CDLogger.Log("태스크 취소!", CDLogType.System);
                }
                catch (Exception e)
                {
                    CDLogger.LogError($"[UniTaskExtensions] 에러 발생: {e.Message}");
                }
                finally
                {
                    if (_forceInvoke)
                        _onComplete?.Invoke();
                }
            }
            InternalRun().Forget();
        }

        public static void ForgetWithFinishCallback<T>(this UniTask<T> task, Action _onComplete = null, bool _forceInvoke = false)
        {
            async UniTaskVoid InternalRun()
            {
                try
                {
                    await task;
                    if (!_forceInvoke)
                        _onComplete?.Invoke();
                }
                catch (OperationCanceledException)
                {
                    CDLogger.Log("태스크 취소!", CDLogType.System);
                }
                catch (Exception e)
                {
                    CDLogger.LogError($"[UniTaskExtensions] 에러 발생: {e.Message}");
                }
                finally
                {
                    if (_forceInvoke)
                        _onComplete?.Invoke();
                }
            }
            InternalRun().Forget();
        }

        public static void ForgetWithFinishCallback<T>(this UniTask<T> task, Action<T> _onComplete = null, bool _forceInvoke = false)
        {
            async UniTaskVoid InternalRun()
            {
                T result = default;

                try
                {
                    result = await task;

                    if (!_forceInvoke)
                        _onComplete?.Invoke(result);
                }
                catch (OperationCanceledException)
                {
                    CDLogger.Log($"{typeof(T)} 태스크 취소!", CDLogType.System);
                }
                catch (Exception e)
                {
                    CDLogger.LogError($"[UniTaskExtensions] 에러 발생: {e.Message}");
                }
                finally
                {
                    if (_forceInvoke)
                        _onComplete?.Invoke(result);
                }
            }
            InternalRun().Forget();
        }
    }
}