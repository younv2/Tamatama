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
        private static T m_Instance;

        public static bool HasInstance => m_Instance != null;
        private static readonly object m_Lock = new object();
        private static bool m_ApplicationIsQuitting;
        public static bool IsQuitting => m_ApplicationIsQuitting;

        // DontDestroy 여부
        protected virtual bool Persistent => true;

        public static T Instance
        {
            get
            {
                if (m_ApplicationIsQuitting)
                {
                    CDLogger.Log($"Instance '{typeof(T)}' already destroyed on application quit.",CDLogType.System);
                    return m_Instance;
                }

                lock (m_Lock)
                {
                    if (m_Instance)
                        return m_Instance;

                    m_Instance = (T)FindAnyObjectByType(typeof(T));

                    if (!m_Instance)
                    {
                        m_Instance = new GameObject(typeof(T).ToString(), typeof(T)).GetComponent<T>();

                        if (!m_Instance)
                        {
                            CDLogger.LogError("Something went really wrong - there should never be more than 1 singleton! Reopening the scene might fix it.");
                        }

                        CDLogger.Log($"An instance of {typeof(T)} is needed in the scene, so '{m_Instance.name}' was created with DontDestroyOnLoad.",CDLogType.System);
                    }

                    if (FindObjectsByType(typeof(T)).Length > 1)
                    {
                        CDLogger.LogError($"Something went really wrong - there should never be more than 1 singleton! Reopening the scene might fix it.");
                    }

                    if (m_Instance.Persistent) DontDestroyOnLoad(m_Instance.gameObject);
                    return m_Instance;
                }
            }
        }

        protected virtual void Awake()
        {
            if (m_Instance &&
                m_Instance != this)
            {
                CDLogger.LogWarning($"{typeof(T)} already exist!");
                Destroy(gameObject);
                return;
            }

            if (!m_Instance)
            {
                m_Instance = (T)this;
                if (Persistent)
                    DontDestroyOnLoad(gameObject);
            }
        }

        protected virtual void OnDestroy()
        {
            if (m_Instance == this)
            {
                m_Instance = null;
            }
        }

        protected virtual void OnApplicationQuit()
        {
            m_ApplicationIsQuitting = true;
        }
    }
}
