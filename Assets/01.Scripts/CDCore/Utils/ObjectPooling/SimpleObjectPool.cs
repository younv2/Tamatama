/*
 SimpleObjectPool v0.1
 
 기능
    - 유니티 엔진의 풀을 이용하여 기본 틀 작업 
 
Todo
    -
 */

using CD.Core;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class SimpleObjectPool<T> where T : Component
{
    private IObjectPool<T> m_Pool;
    private T m_Prefab;
    private Transform m_Parent;

    private HashSet<T> m_ActiveObjects = new();

    public void Init(T _prefab, Transform _parent, int _minObjectCount = 4, int _maxSize = 100)
    {
        m_Prefab = _prefab;
        m_Parent = _parent;

        m_Pool = new ObjectPool<T>(
            createFunc: OnCreateItem,
            actionOnGet: OnGetItem,
            actionOnRelease: OnReleaseItem,
            actionOnDestroy: OnDestroyItem,
            collectionCheck: true,
            defaultCapacity: _minObjectCount,
            maxSize: _maxSize
        );

    }
    public void SetParent(Transform _newParent)
    {
        m_Parent = _newParent;
    }
    private void OnReleaseItem(T _item)
    {
        if (_item is IPoolable poolable)
        {
            poolable.OnRelease();
        }

        m_ActiveObjects.Remove(_item);
        _item.gameObject.SetActive(false);

        if (_item.transform.parent != m_Parent)
        {
            _item.transform.SetParent(m_Parent);
        }
    }
    private void OnDestroyItem(T item)
    {
        Object.Destroy(item.gameObject);
    }
    private void OnGetItem(T item)
    {
        item.gameObject.SetActive(true);
        m_ActiveObjects.Add(item); // 활동 명단에 등록
    }

    private T OnCreateItem()
    {
        return Object.Instantiate(m_Prefab, m_Parent);
    }

    public T Get() => m_Pool.Get();
    public void Release(T item){
        m_Pool.Release(item);
    } 
    public int ActiveObjectCount => m_ActiveObjects.Count;
    public void ReleaseAll()
    {
        var activeList = new List<T>(m_ActiveObjects);

        foreach (var item in activeList)
        {
            if (item != null && item.gameObject.activeSelf)
            {
                m_Pool.Release(item);
            }
        }

        m_ActiveObjects.Clear();
    }
}