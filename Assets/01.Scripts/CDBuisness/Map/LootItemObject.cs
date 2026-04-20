using UnityEngine;
using CD.Core;

public class LootItemObject : MonoBehaviour
{
    public BaseInventoryItemData ItemData;
    private bool m_IsCollected = false;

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
