using CD.Core;
using UnityEngine;

public static class ItemEffectHandler
{
    public static bool ApplyEffect(string _itemId)
    {
        if (string.IsNullOrEmpty(_itemId)) return false;

        ItemType type = ItemMetaDataUtil.GetItemTypeInId(_itemId);

        switch (type)
        {
            case ItemType.Egg:
                return ProcessEggEffect(ItemMetaDataUtil.GetItemTargetIdInId(_itemId));

            case ItemType.Goods:
                return ProcessGoodsEffect(ItemMetaDataUtil.GetItemTargetIdInId(_itemId));

            default:
                CDLogger.LogWarning($"아이템 타입({type})에 대한 효과 로직이 정의되지 않았습니다.");
                return false;
        }
    }

    private static bool ProcessEggEffect(string _itemId)
    {
        // HatchSystem을 통해 부화 시작
        return HatchSystem.Instance.StartHatch(_itemId);
    }

    private static bool ProcessGoodsEffect(string _itemId)
    {
        CDLogger.Log($"[효과 발동] 소모품 사용: {_itemId}", CDLogType.Gameplay);
        return true;
    }
}
