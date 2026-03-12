using CD.Core;
using UnityEngine;

public static class ItemEffectHandler
{
    public static void ApplyEffect(string _itemId)
    {
        if (string.IsNullOrEmpty(_itemId)) return;

        ItemType type = ItemMetaDataUtil.GetItemTypeInId(_itemId);

        switch (type)
        {
            case ItemType.Egg:
                ProcessEggEffect(_itemId);
                break;

            case ItemType.Goods:
                ProcessGoodsEffect(_itemId);
                break;

            default:
                CDLogger.LogWarning($"아이템 타입({type})에 대한 효과 로직이 정의되지 않았습니다.");
                break;
        }
    }

    private static void ProcessEggEffect(string _itemId)
    {
        // HatchSystem을 통해 부화 시작
        HatchSystem.Instance.StartHatch(_itemId);
    }

    private static void ProcessGoodsEffect(string _itemId)
    {
        CDLogger.Log($"[효과 발동] 소모품 사용: {_itemId}", CDLogType.Gameplay);
    }
}
