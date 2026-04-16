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
            // ResultData를 JObject로 변환하여 필요한 값만 쏙쏙!
            var data = res.ResultData;
            
            NetworkManager.Instance.SetAccessTokenKey(data["AccessToken"]?.ToString() ?? "");
            string refreshToken = data["RefreshToken"]?.ToString();
            string uid = data["Uid"]?.ToString();

            PlayerPrefs.SetString("RefreshToken", refreshToken);

            CDLogger.Log($"✅ 로그인 성공! Uid: {uid}");
            return true;
        }
        
        return false;
    }
}