using System.Collections.Generic;
using UnityEngine;
using CD.Core;
using Cysharp.Threading.Tasks;

namespace CD.Core
{
    public class SafeAreaManager : Singleton<SafeAreaManager>, IInitializable
    {
        private List<CD.Core.UGUI.UISafeArea> m_Areas = new List<CD.Core.UGUI.UISafeArea>();
        private Rect m_CachedSafeArea;
        private Vector2Int m_CachedScreenSize;

        public Vector2 MinAnchor { get; private set; }
        public Vector2 MaxAnchor { get; private set; }

        public System.Action OnSafeAreaChanged;

        public bool IsInit { get; private set; }

        public UniTask InitAsync()
        {
            m_CachedSafeArea = Screen.safeArea;
            m_CachedScreenSize = new Vector2Int(Screen.width, Screen.height);

            CalculateAnchor();

            IsInit = true;
            return UniTask.CompletedTask;
        }

        public void Register(CD.Core.UGUI.UISafeArea _area)
        {
            _area.Run(MinAnchor, MaxAnchor);
            m_Areas.Add(_area);
        }

        public void UnRegister(CD.Core.UGUI.UISafeArea _area)
        {
            m_Areas.Remove(_area);
        }

        private void CalculateAnchor()
        {
            Vector2 minAnchor = m_CachedSafeArea.position;
            Vector2 maxAnchor = minAnchor + m_CachedSafeArea.size;

            MinAnchor = new Vector2(minAnchor.x / m_CachedScreenSize.x, minAnchor.y / m_CachedScreenSize.y);
            MaxAnchor = new Vector2(maxAnchor.x / m_CachedScreenSize.x, maxAnchor.y / m_CachedScreenSize.y);

            for (int cnt = 0; cnt < m_Areas.Count; ++cnt)
            {
                m_Areas[cnt].Run(MinAnchor, MaxAnchor);
            }

            OnSafeAreaChanged?.Invoke();
        }
    }
}
