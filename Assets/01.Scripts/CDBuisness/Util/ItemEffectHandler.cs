using CD.Core;
using UnityEngine;

public static class ItemEffectHandler
{
    public static bool ApplyEffect(string _itemId)
    {
        if (string.IsNullOrEmpty(_itemId)) return false;

        var data = ItemMetaDataUtil.GetItemMetaData(_itemId);
        if (data == null) return false;

        switch (data.Type)
        {
            case ItemType.Egg:
                return ProcessEggEffect(data.Id, data.TargetId); // 원본 ID와 타겟 ID 모두 전달

            case ItemType.Goods:
                return ProcessGoodsEffect(data.TargetId);

            default:
                CDLogger.LogWarning($"아이템 타입({data.Type})에 대한 효과 로직이 정의되지 않았습니다.");
                return false;
        }
    }

    private static bool ProcessEggEffect(string _originalItemId, string _targetId)
    {
        var eggDetail = DataManager.Instance.GameData.GetEggDetail(_targetId);
        if (eggDetail == null)
        {
            CDLogger.LogError($"알 상세 정보를 찾을 수 없습니다: {_targetId}");
            return false;
        }

        // HatchSystem을 통해 부화 시작
        return HatchSystem.Instance.StartHatch(_originalItemId, eggDetail);
    }

    private static bool ProcessGoodsEffect(string _itemId)
    {
        CDLogger.Log($"[효과 발동] 소모품 사용: {_itemId}", CDLogType.Gameplay);
        return true;
    }
}
