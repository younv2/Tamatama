using UnityEngine;
using CD.Core;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class FloatingTextManager : Singleton<FloatingTextManager>
{
    private SimpleObjectPool<FloatingText> m_Pool = new();
    private FloatingText m_Prefab;
    private Transform m_WorldRoot;

    public async UniTask Init()
    {
        // 프리팹 로드
        m_Prefab = await ResourcesSystem.Instance.LoadResourceAsync<GameObject>("Prefabs/UI/Element/FloatingText_World.prefab")
            .ContinueWith(go => go.GetComponent<FloatingText>());

        // 월드 상의 텍스트들을 모아둘 빈 오브젝트 생성
        GameObject rootGo = new GameObject("FloatingTextRoot");
        m_WorldRoot = rootGo.transform;
        
        m_Pool.Init(m_Prefab, m_WorldRoot);
    }

    public void Show(Vector3 _worldPos, string _text, Color _color)
    {
        if (m_WorldRoot == null) return;

        var floatingText = m_Pool.Get();
        // 월드 좌표 그대로 사용
        floatingText.PlayAsync(_text, _color, _worldPos).ContinueWith(() => m_Pool.Release(floatingText)).Forget();
    }

    public void ShowGold(Vector3 _worldPos, long _amount)
    {
        string text = _amount > 0 ? $"+{_amount:N0}" : $"{_amount:N0}";
        Color color = _amount > 0 ? Color.yellow : Color.red;
        Show(_worldPos + Vector3.up * 0.8f, text, color);
    }
}
