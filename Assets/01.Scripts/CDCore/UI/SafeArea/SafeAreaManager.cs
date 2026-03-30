using System.Collections.Generic;
using UnityEngine;
using CD.Core;
using Cysharp.Threading.Tasks;

namespace CD.Core.UGUI
{
    public class SafeAreaManager : Singleton<SafeAreaManager>, IInitializable
    {
    private List<UISafeArea> m_Areas = new List<UISafeArea>();
    private Rect m_CachedSafeArea;
    private Vector2Int m_CachedScreenSize;

    private Vector2 m_MinAnchor;
    private Vector2 m_MaxAnchor;

    public bool IsInit { get; private set; }

    public UniTask InitAsync()
    {
        m_CachedSafeArea = Screen.safeArea;
        m_CachedScreenSize = new Vector2Int(Screen.width, Screen.height);

        CalculateAnchor();

        IsInit = true;
        return UniTask.CompletedTask;

    }

    public void Register(UISafeArea _area)
    {
        _area.Run(m_MinAnchor, m_MaxAnchor);
        m_Areas.Add(_area);
    }

    public void UnRegister(UISafeArea _area)
    {
        m_Areas.Remove(_area);
    }

    private void CalculateAnchor()
    {
        Vector2 minAnchor = m_CachedSafeArea.position;
        Vector2 maxAnchor = minAnchor + m_CachedSafeArea.size;

        m_MinAnchor = minAnchor / m_CachedScreenSize;
        m_MaxAnchor = maxAnchor / m_CachedScreenSize;

        for (int cnt = 0; cnt < m_Areas.Count; ++cnt)
        {
            m_Areas[cnt].Run(m_MinAnchor, m_MaxAnchor);
        }
    }

    UniTask IInitializable.InitAsync()
    {
        throw new System.NotImplementedException();
    }
}
}
