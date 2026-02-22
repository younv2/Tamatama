/*
 MonoSingleton v0.1

기능
    - MonoBehaviour를 상속받은 싱글톤을 클래스화  
    - DontDestoryObject 여부 선택
 Todo
    -
 
 */
using UnityEngine;

namespace CD.Core
{
    public class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
    {
        private static T _instance;

        public static bool HasInstance => _instance != null;
        private static readonly object Lock = new object();
        private static bool _applicationIsQuitting;

        // DontDestroy 여부
        protected virtual bool Persistent => true;

        public static T Instance
        {
            get
            {
                if (_applicationIsQuitting)
                {
                    CDLogger.Log($"Instance '{typeof(T)}' already destroyed on application quit.",CDLogType.System);
                    return _instance;
                }

                lock (Lock)
                {
                    if (_instance)
                        return _instance;

                    _instance = (T)FindAnyObjectByType(typeof(T));

                    if (!_instance)
                    {
                        _instance = new GameObject(typeof(T).ToString(), typeof(T)).GetComponent<T>();

                        if (!_instance)
                        {
                            CDLogger.LogError("Something went really wrong - there should never be more than 1 singleton! Reopening the scene might fix it.");
                        }

                        CDLogger.Log($"An instance of {typeof(T)} is needed in the scene, so '{_instance.name}' was created with DontDestroyOnLoad.",CDLogType.System);
                    }

                    if (FindObjectsByType(typeof(T), FindObjectsSortMode.None).Length > 1)
                    {
                        CDLogger.LogError($"Something went really wrong - there should never be more than 1 singleton! Reopening the scene might fix it.");
                    }

                    if (_instance.Persistent) DontDestroyOnLoad(_instance.gameObject);
                    return _instance;
                }
            }
        }

        protected virtual void Awake()
        {
            if (_instance &&
                _instance != this)
            {
                CDLogger.LogWarning($"{typeof(T)} already exist!");
                Destroy(gameObject);
                return;
            }

            if (!_instance)
            {
                _instance = (T)this;
                if (Persistent)
                    DontDestroyOnLoad(gameObject);
            }
        }

        protected virtual void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

        protected virtual void OnApplicationQuit()
        {
            _applicationIsQuitting = true;
        }
    }
}
