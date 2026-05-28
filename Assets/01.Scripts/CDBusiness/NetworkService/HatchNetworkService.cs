using CD.Core;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

/// <summary>
/// 부화(HATCH_INFO) 서버 API — 응답 HATCH_INFO로 클라이언트 동기화
/// </summary>
public static class HatchNetworkService
{
    private const string StartPath = "/Hatch/Start";
    private const string FinishPath = "/Hatch/Finish";
    private const string InstantPath = "/Hatch/Instant";
    private const string ReduceTimeByAdPath = "/Hatch/ReduceTimeByAd";
    private const string CancelPath = "/Hatch/Cancel";

    public static async UniTask<bool> StartHatchAsync(string _itemId, int _nestIdx = -1, int _eggIdx = -1)
    {
        var body = new Dictionary<string, object> { { "ItemId", _itemId } };
        if (_nestIdx >= 0) body["NestIdx"] = _nestIdx;
        if (_eggIdx >= 0) body["EggIdx"] = _eggIdx;
        return await PostAsync(StartPath, body, "StartHatch");
    }

    public static async UniTask<bool> FinishHatchAsync(int _nestIdx, int _eggIdx)
    {
        return await PostAsync(FinishPath, SlotBody(_nestIdx, _eggIdx), "FinishHatch");
    }

    public static async UniTask<bool> InstantHatchAsync(int _nestIdx, int _eggIdx)
    {
        return await PostAsync(InstantPath, SlotBody(_nestIdx, _eggIdx), "InstantHatch");
    }

    public static async UniTask<bool> ReduceHatchTimeByAdAsync(int _nestIdx, int _eggIdx)
    {
        return await PostAsync(ReduceTimeByAdPath, SlotBody(_nestIdx, _eggIdx), "ReduceTimeByAd");
    }

    public static async UniTask<bool> CancelHatchAsync(int _nestIdx, int _eggIdx)
    {
        return await PostAsync(CancelPath, SlotBody(_nestIdx, _eggIdx), "CancelHatch");
    }

    private static Dictionary<string, object> SlotBody(int _nestIdx, int _eggIdx) =>
        new() { { "NestIdx", _nestIdx }, { "EggIdx", _eggIdx } };

    private static async UniTask<bool> PostAsync(string _path, Dictionary<string, object> _body, string _action)
    {
        if (string.IsNullOrEmpty(NetworkManager.Instance.GetAccessTokenKey()))
            return false;

        if (DataManager.Instance?.PlayerData == null)
            return false;

        string reqJson = JsonConvert.SerializeObject(_body);
        string resJson = await NetworkManager.Instance.RequestAsync(_path, HttpMethod.POST, reqJson);
        return TryApplyMutationResponse(resJson, _action);
    }

    private static bool TryApplyMutationResponse(string _resJson, string _action)
    {
        if (string.IsNullOrEmpty(_resJson))
            return false;

        var res = JsonConvert.DeserializeObject<NetResponse>(_resJson);
        if (res == null || res.ResultCode != NetResultCode.Succeed)
            return false;

        ApplyMutationResult(DataManager.Instance.PlayerData, res.ResultData);
        CDLogger.Log($"[HatchNetwork] {_action} 성공", CDLogType.System);
        return true;
    }

    public static void ApplyMutationResult(PlayerData _playerData, JToken _resultData)
    {
        if (_playerData == null || _resultData == null)
            return;

        ApplyHatchInfo(_playerData, _resultData["HATCH_INFO"]);

        if (_resultData["INVENTORY_INFO"] != null)
            PlayerService.ApplyInventoryFromServer(_playerData, _resultData["INVENTORY_INFO"]);
    }

    public static void ApplyHatchInfo(PlayerData _playerData, JToken _hatchInfo)
    {
        if (_playerData == null || _hatchInfo == null)
            return;

        var hatchData = _hatchInfo.ToObject<HatchData>();
        if (hatchData?.Nests == null || hatchData.Nests.Count == 0)
            return;

        _playerData.HatchData = hatchData;
    }
}
