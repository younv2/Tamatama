using System;
using CD.Core;

public static class ItemMetaDataUtil
{
    public static bool IsValidItemId(string _itemId)
    {
        if (string.IsNullOrEmpty(_itemId)) return false;
        return DataManager.Instance.GameData.ItemSettingData.ItemDataDic.ContainsKey(_itemId);
    }

    public static ItemSettingDataElement GetItemMetaData(string _itemId)
    {
        if (DataManager.Instance.GameData.ItemSettingData.ItemDataDic.TryGetValue(_itemId, out var data))
        {
            return data;
        }
        return null;
    }

    // 최대 스택 수 반환
    public static long GetItemMaxStack(string _itemId)
    {
        var data = GetItemMetaData(_itemId);
        return data != null ? data.MaxStack : 99; // 기본값 99
    }

    // ID에서 타입 추출 (데이터 필드 기반으로 변경)
    public static ItemType GetItemTypeInId(string _itemId)
    {
        var data = GetItemMetaData(_itemId);
        if (data == null)
        {
            CDLogger.LogError($"[ItemMetaDataUtil] 아이템 데이터를 찾을 수 없어 타입을 알 수 없습니다: {_itemId}");
            return ItemType.None;
        }
        return data.Type;
    }
    public static string GetItemTargetIdInId(string _itemId)
    {
        var data = GetItemMetaData(_itemId);
        if (data == null)
        {
            CDLogger.LogError($"[ItemMetaDataUtil] 아이템 데이터를 찾을 수 없어 타입을 알 수 없습니다: {_itemId}");
            return null;
        }
        return data.TargetId;
    }

    // ID에서 등급 추출 (데이터 필드 기반으로 변경)
    public static ItemGrade GetItemGradeInId(string _itemId)
    {
        var data = GetItemMetaData(_itemId);
        if (data == null)
        {
            CDLogger.LogError($"[ItemMetaDataUtil] 아이템 데이터를 찾을 수 없어 등급을 알 수 없습니다: {_itemId}");
            return ItemGrade.Normal;
        }
        return data.Grade;
    }

    // [추가] 장착 부위 추출
    public static EquipmentType GetEquipType(string _itemId)
    {
        var data = GetItemMetaData(_itemId);
        if (data == null) return EquipmentType.None;
        return data.EquipType;
    }
}