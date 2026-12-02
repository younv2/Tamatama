using CD.Core;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

/// <summary>
/// 로그인 응답의 서버 유저 데이터를 클라이언트 PlayerData에 반영합니다.
/// </summary>
public static class PlayerService
{
    private static JToken m_PendingServerUser;

    public static bool HasPendingServerUser => m_PendingServerUser != null;

    public static void StorePendingServerUser(JToken _userData)
    {
        m_PendingServerUser = _userData?.DeepClone();
    }

    public static void ClearPendingServerUser()
    {
        m_PendingServerUser = null;
    }

    /// <summary>
    /// DataManager.InitAsync에서 GameData 로드 후 호출합니다.
    /// </summary>
    public static void ApplyPendingServerUser(PlayerData _playerData)
    {
        if (_playerData == null || m_PendingServerUser == null)
            return;

        ApplyServerUser(_playerData, m_PendingServerUser);
        ClearPendingServerUser();

        SaveManager.Instance.SaveData(GlobalData.Key.PlayerData, _playerData);
        CDLogger.Log("[PlayerService] 서버 유저 데이터 적용 및 로컬 캐시 저장 완료", CDLogType.System);
    }

    public static void ApplyServerUser(PlayerData _playerData, JToken _userData)
    {
        if (_playerData == null || _userData == null)
            return;

        ApplyUserInfo(_playerData, _userData["USER_INFO"]);
        ApplyInventoryFromServer(_playerData, _userData["INVENTORY_INFO"]);
        ApplyHatchInfo(_playerData, _userData["HATCH_INFO"]);
        ApplyTamaInfo(_playerData, _userData["TAMA_INFO"]);

        _playerData.IsNewUser = false;
    }

    private static void ApplyUserInfo(PlayerData _playerData, JToken _userInfo)
    {
        if (_userInfo == null)
            return;

        string nickname = _userInfo["Nickname"]?.ToString();
        if (!string.IsNullOrEmpty(nickname))
            _playerData.Nickname = nickname;
    }

    public static void ApplyInventoryFromServer(PlayerData _playerData, JToken _inventoryInfo)
    {
        ApplyInventoryInfo(_playerData, _inventoryInfo);
    }

    private static void ApplyHatchInfo(PlayerData _playerData, JToken _hatchInfo)
    {
        HatchNetworkService.ApplyHatchInfo(_playerData, _hatchInfo);
    }

    private static void ApplyInventoryInfo(PlayerData _playerData, JToken _inventoryInfo)
    {
        if (_inventoryInfo is not JObject inventoryRoot)
            return;

        _playerData.InventoryData.ItemDatas.Clear();
        _playerData.InventoryData.SetupData();

        foreach (var typeProperty in inventoryRoot.Properties())
        {
            if (typeProperty.Value is not JObject typeBucket)
                continue;

            if (!Enum.TryParse(typeProperty.Name, true, out ItemType itemType))
            {
                CDLogger.LogWarning($"[PlayerService] 알 수 없는 인벤토리 타입: {typeProperty.Name}", CDLogType.System);
                continue;
            }

            foreach (var itemProperty in typeBucket.Properties())
            {
                JToken slot = itemProperty.Value;
                string itemId = slot?["Key"]?.ToString() ?? itemProperty.Name;
                long count = slot?["Count"]?.Value<long>() ?? 0;

                if (count <= 0 || string.IsNullOrEmpty(itemId))
                    continue;

                if (itemType == ItemType.Goods && itemId == GlobalData.ID.Gold)
                {
                    _playerData.Gold = count;
                    continue;
                }

                if (!ItemMetaDataUtil.IsValidItemId(itemId))
                {
                    CDLogger.LogWarning($"[PlayerService] 스킵 — 미등록 아이템: {itemId}", CDLogType.System);
                    continue;
                }

                PlayerInventoryUtil.AddItem(itemId, count);
            }
        }
    }

    private static void ApplyTamaInfo(PlayerData _playerData, JToken _tamaInfo)
    {
        if (_tamaInfo == null)
            return;

        // 서버 TAMA_INFO 스키마 확정 전: 배열/Characters 키가 있을 때만 반영
        JToken charactersToken = _tamaInfo.Type == JTokenType.Array
            ? _tamaInfo
            : _tamaInfo["Characters"];

        if (charactersToken == null || charactersToken.Type != JTokenType.Array)
            return;

        var characters = charactersToken.ToObject<List<TamaData>>();
        if (characters == null || characters.Count == 0)
            return;

        _playerData.Characters = characters;
    }
}
