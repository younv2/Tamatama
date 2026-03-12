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
    public static int GetItemMaxStack(string _itemId)
    {
        var data = GetItemMetaData(_itemId);
        return data != null ? data.MaxStack : 99; // 기본값 99
    }

    // ID에서 타입 추출
    public static ItemType GetItemTypeInId(string _itemId)
    {
        if (string.IsNullOrEmpty(_itemId)) return ItemType.None;
        return (ItemType)Enum.Parse(typeof(ItemType), _itemId.Split('_')[0]);
    }

    // ID에서 등급 추출
    public static ItemGrade GetItemGradeInId(string _itemId)
    {
        if (string.IsNullOrEmpty(_itemId)) return ItemGrade.Normal;
        return (ItemGrade)Enum.Parse(typeof(ItemGrade), _itemId.Split('_')[1]);
    }
}