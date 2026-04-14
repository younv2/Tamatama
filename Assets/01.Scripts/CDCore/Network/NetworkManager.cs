
using Cysharp.Threading.Tasks;
using System;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace CD.Core
{
    public class NetworkManager : MonoSingleton<NetworkManager>
    {
        private string m_BaseUrl = "https://Tamatama-Server.onrender.com";
        private string m_TokenKey = "AuthToken";

        // [2] 자동 헤더 삽입형 공용 통신 함수
        // 앞으로 모든 유저 정보 수정이나 던전 결과 등은 이 함수를 거칩니다.
        public async UniTask<string> RequestAsync(string endpoint, string method, string jsonData = null)
        {
            string url = m_BaseUrl + endpoint;
            var request = new UnityWebRequest(url, method);

            if (jsonData != null)
            {
                byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            }
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            // ⭐ 핵심: 저장된 토큰 자동 삽입
            string savedToken = PlayerPrefs.GetString(m_TokenKey, "");
            if (!string.IsNullOrEmpty(savedToken))
            {
                request.SetRequestHeader("Authorization", $"Bearer {savedToken}");
            }

            try
            {
                await request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    return request.downloadHandler.text;
                }
                else
                {
                    Debug.LogError($"요청 실패 ({request.responseCode}): {request.error}");
                    return null;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"통신 중 예외 발생: {e.Message}");
                return null;
            }
            finally
            {
                request.Dispose();
            }
        }
    }
}