using System.Collections.Generic;
using UnityEngine;
using CD.Core;

public class LootItemObject : MonoBehaviour
{
    private static readonly List<LootItemObject> m_ActiveLoots = new();

    public BaseInventoryItemData ItemData;
    private bool m_IsCollected = false;

    private void OnEnable()
    {
        if (!m_ActiveLoots.Contains(this))
            m_ActiveLoots.Add(this);
    }

    private void OnDestroy()
    {
        m_ActiveLoots.Remove(this);
    }

    public static LootItemObject GetNearest(Vector3 _position, float _maxRange)
    {
        LootItemObject nearest = null;
        float minDist = _maxRange;

        for (int i = m_ActiveLoots.Count - 1; i >= 0; i--)
        {
            var loot = m_ActiveLoots[i];
            if (loot == null)
            {
                m_ActiveLoots.RemoveAt(i);
                continue;
            }

            float dist = Vector3.Distance(_position, loot.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = loot;
            }
        }
        return nearest;
    }

    public void Init(BaseInventoryItemData _data)
    {
        ItemData = _data;
        m_IsCollected = false;
        
        // 시각적 표현 (아이콘 등) 설정 로직 추가 가능
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        // TODO: ItemSettingData에서 아이콘 가져와서 SpriteRenderer에 세팅
    }

    public bool OnCollect(TamaObject _collector)
    {
        if (m_IsCollected) return false;

        if (_collector.Data.AddItem(ItemData))
        {
            m_IsCollected = true;
            CDLogger.Log($"아이템 수집 완료: {ItemData.Id}", CDLogType.Gameplay);
            Destroy(gameObject);
            return true;
        }

        return false;
    }
}
