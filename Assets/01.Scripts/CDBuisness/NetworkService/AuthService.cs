using CD.Core;
using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

public static class AuthService 
{
    [Serializable]
    public class LoginResponse {
        public string status;
        public string message;
        public string token;
    }
    public static async UniTask<bool> Login() 
    {
        string deviceId = SystemInfo.deviceUniqueIdentifier;
        // NetworkManager의 공용 메서드를 호출만 함
        string json = await NetworkManager.Instance.RequestAsync($"/login/{deviceId}", "GET");

        if (string.IsNullOrEmpty(json)) return false;

        var res = JsonUtility.FromJson<LoginResponse>(json);
        PlayerPrefs.SetString("AuthToken", res.token);
        CDLogger.Log(res.token);
        return true;
    }
}