/*
    ResourcesSystem v0.1

    기능 
        - 모든 어드레서블 리소스를 여기서 관리 하기 위함

    Todo
        
*/
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using Object = UnityEngine.Object;
namespace CD.Core
{
    public class ResourcesSystem : Singleton<ResourcesSystem>, IInitializable
    {
        private Dictionary<string, AsyncOperationHandle> m_Handles = new();

        public bool IsInit { get; private set; }

        public async UniTask InitAsync()
        {
            if (IsInit) return;

            await Addressables.InitializeAsync().ToUniTask();

            IsInit = true;
        }

        public async UniTask<T> LoadResourceAsync<T>(string _path) where T : Object
        {
            if (m_Handles.TryGetValue(_path, out var handle))
            {
                if (!handle.IsDone)
                    await handle.ToUniTask();

                if (handle.Result is not T result)
                {
                    CDLogger.LogError($"타입 불일치! Path: {_path}, Requested: {typeof(T)}, Cached: {handle.Result?.GetType()}");
                    return null;
                }
                return result;
            }

            var h = Addressables.LoadAssetAsync<T>(_path);
            m_Handles[_path] = h;

            try
            {
                await h.ToUniTask();

                if (h.Status == AsyncOperationStatus.Succeeded)
                {
                    return h.Result as T;
                }
                else
                {
                    CDLogger.LogError($"[ResourcesSystem] 로드 실패: {_path}");
                    m_Handles.Remove(_path);
                    return null;
                }
            }
            catch (Exception e)
            {
                CDLogger.LogError($"[ResourcesSystem] 예외 발생: {e.Message}");
                m_Handles.Remove(_path);
                return null;
            }
        }

        public async UniTask<IList<Sprite>> LoadSpritesAsync(string _path)
        {
            if (m_Handles.TryGetValue(_path, out var handle))
            {
                if (!handle.IsDone)
                    await handle.ToUniTask();

                return handle.Result as IList<Sprite>;
            }

            var h = Addressables.LoadAssetAsync<IList<Sprite>>(_path);
            m_Handles[_path] = h;

            try
            {
                await h.ToUniTask();

                if (h.Status == AsyncOperationStatus.Succeeded)
                {
                    return h.Result;
                }
                else
                {
                    CDLogger.LogError($"[ResourcesSystem] 스프라이트 리스트 로드 실패: {_path}");
                    m_Handles.Remove(_path);
                    return null;
                }
            }
            catch (Exception e)
            {
                CDLogger.LogError($"[ResourcesSystem] 스프라이트 리스트 예외 발생: {e.Message}");
                m_Handles.Remove(_path);
                return null;
            }
        }

        public void LoadResourceAsync<T>(string _path, Action<T> _finishCallback) where T : Object
        {
            LoadResourceAsync<T>(_path).ContinueWith(result => _finishCallback?.Invoke(result)).Forget();
        }
        public T LoadResource<T>(string _path) where T : Object
        {
            if (m_Handles.TryGetValue(_path, out var handle))
                return handle.Result as T;

            bool keyExists = false;
            foreach (var locator in Addressables.ResourceLocators)
            {
                if (locator.Locate(_path, typeof(T), out IList<IResourceLocation> locs))
                {
                    keyExists = true;
                    break;
                }
            }

            if (!keyExists)
                return null;

            var h = Addressables.LoadAssetAsync<T>(_path);
            T resource = h.WaitForCompletion();

            m_Handles[_path] = h;
            return resource;
        }
        public void Unload(string _path)
        {
            if (m_Handles.TryGetValue(_path, out var handle))
            {
                Addressables.Release(handle);
                m_Handles.Remove(_path);
            }
        }

        public void ClearAllHandles()
        {
            foreach (var handle in m_Handles.Values)
            {
                Addressables.Release(handle);
            }
            m_Handles.Clear();
        }
    }
}
