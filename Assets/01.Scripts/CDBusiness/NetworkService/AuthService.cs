using CD.Core;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using UnityEngine;

public static class AuthService
{
    public static async UniTask<bool> Login(string _refreshToken = "")
    {
        // [Request] 딕셔너리로 가볍게!
        var req = new Dictionary<string, object> { 
            { "DeviceId", SystemInfo.deviceUniqueIdentifier },
            { "RefreshToken", _refreshToken}
        };
        string reqJson = JsonConvert.SerializeObject(req);

        string resJson = await NetworkManager.Instance.RequestAsync("/Auth/Login", HttpMethod.POST, reqJson);
        if (string.IsNullOrEmpty(resJson)) return false;

        // [Response] 공통 규격으로 먼저 파싱
        var res = JsonConvert.DeserializeObject<NetResponse>(resJson);

        if (res.ResultCode == NetResultCode.Succeed)
        {
            var data = res.ResultData;

            string accessToken = res.NewAccessToken;
            if (string.IsNullOrEmpty(accessToken))
                accessToken = data?["AccessToken"]?.ToString() ?? "";

            string refreshToken = res.NewRefreshToken;
            if (string.IsNullOrEmpty(refreshToken))
                refreshToken = data?["RefreshToken"]?.ToString() ?? "";

            string uid = data?["Uid"]?.ToString();

            NetworkManager.Instance.SetAccessTokenKey(accessToken);

            if (!string.IsNullOrEmpty(refreshToken))
                PlayerPrefs.SetString("RefreshToken", refreshToken);

            PlayerService.StorePendingServerUser(data);
            PlayerPrefs.SetString("Uid", uid ?? "");

            CDLogger.Log($"로그인 성공! Uid: {uid}", CDLogType.System);
            return true;
        }
        
        return false;
    }
}