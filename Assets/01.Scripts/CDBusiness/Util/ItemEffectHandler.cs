using CD.Core;
using Cysharp.Threading.Tasks;

public static class ItemEffectHandler
{
    public static async UniTask<bool> ApplyEffectAsync(string _itemId)
    {
        if (string.IsNullOrEmpty(_itemId)) return false;

        var data = ItemMetaDataUtil.GetItemMetaData(_itemId);
        if (data == null) return false;

        switch (data.Type)
        {
            case ItemType.Egg:
                return await HatchSystem.Instance.StartHatchAsync(_itemId);

            case ItemType.Goods:
                return ProcessGoodsEffect(data.Id);

            default:
                CDLogger.LogWarning($"아이템 타입({data.Type})에 대한 효과 로직이 정의되지 않았습니다.");
                return false;
        }
    }

    private static bool ProcessGoodsEffect(string _itemId)
    {
        CDLogger.Log($"[효과 발동] 소모품 사용: {_itemId}", CDLogType.Gameplay);
        return true;
    }
}
