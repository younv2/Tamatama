/*
 Singleton v0.1

기능 
    - 싱글톤 클래스화 
 Todo
    -
 
 */

namespace CD.Core
{
    public abstract class Singleton<T> where T : class, new()
    {
        private static T m_Instance;
        public static T Instance
        {
            get
            {
                if (m_Instance == null)
                    m_Instance = new T();
                return m_Instance;
            }
        }
    }
}
