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
        private static T _instance;
        public static T Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new T();
                return _instance;
            }
        }
    }
}
