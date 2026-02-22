using Cysharp.Threading.Tasks;
using System;

public static class UniTaskExtensions
{
    public static void ForgetWithFinishCallback(this UniTask task, Action _onComplete = null, bool _forceInvoke = false)
    {
        async UniTaskVoid InternalRun()
        {
            try
            {
                await task;
                if(!_forceInvoke)
                    _onComplete?.Invoke();
            }
            catch (OperationCanceledException)
            {
                UnityEngine.Debug.Log("태스크 취소!");
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogException(e);
            }
            finally
            {
                if(_forceInvoke)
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
                UnityEngine.Debug.Log("태스크 취소!");
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogException(e);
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
            bool isSuccess = false;

            try
            {
                result = await task;
                isSuccess = true;

                if (!_forceInvoke)
                    _onComplete?.Invoke(result);
            }
            catch (OperationCanceledException)
            {
                UnityEngine.Debug.Log($"{typeof(T)} 태스크 취소!");
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogException(e);
            }
            finally
            {
                // 성공했을 때만 값을 전달할지, 
                // 아니면 실패 시 default(T)라도 전달할지에 따라 분기가 갈립니다.
                if (_forceInvoke)
                    _onComplete?.Invoke(result);
            }
        }
        InternalRun().Forget();
    }
}