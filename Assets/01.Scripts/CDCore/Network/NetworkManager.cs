
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using System;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;


[Serializable]
public class NetResponse
{
    public NetResultCode ResultCode;      // 0이면 성공
    public string ErrorMessage;
    public string ToastMessage;

    public JToken ResultData;

    /// <summary>로그인·토큰 갱신 시 루트 레벨로 내려오는 액세스 토큰</summary>
    public string NewAccessToken;
    /// <summary>로그인·토큰 갱신 시 루트 레벨로 내려오는 리프레시 토큰</summary>
    public string NewRefreshToken;
}
namespace CD.Core
{
    public class NetworkManager : MonoSingleton<NetworkManager>
    {
        private string m_BaseUrl = "https://Tamatama-Server.onrender.com";
        private string m_AccessTokenKey = "";

        public string GetAccessTokenKey()
        {
            return m_AccessTokenKey;
        }
        public void SetAccessTokenKey(string _key)
        {
            m_AccessTokenKey = _key;
        }
        /// <summary>
        /// [통합 통신 함수] 모든 API 요청은 이 함수를 거칩니다.
        /// </summary>
        /// <param name="endpoint">API 주소 (예: /Auth/Login)</param>
        /// <param name="method">HTTP 메서드 (GET, POST 등)</param>
        /// <param name="jsonData">보낼 데이터 (JSON 문자열, 없을 경우 null)</param>
        /// <returns>서버에서 받은 JSON 결과 문자열</returns>
        public async UniTask<string> RequestAsync(string endpoint, HttpMethod method, string jsonData = null)
        {
            string url = m_BaseUrl + endpoint;

            var request = new UnityWebRequest(url, method.ToString());

            // 3. POST/PUT 등 바디(데이터)가 있는 경우 JSON 문자열을 바이트 배열로 인코딩하여 담습니다.
            if (jsonData != null)
            {
                byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            }

            // 서버의 응답 데이터를 받아낼 버퍼를 생성합니다.
            request.downloadHandler = new DownloadHandlerBuffer();

            // 서버가 JSON으로 인식하게 함
            request.SetRequestHeader("Content-Type", "application/json");

            // 5. 저장된 토큰이 있다면 인증 헤더에 자동 삽입
            // 이후 서버의 NetworkSystem.VerifyToken 미들웨어에서 이 토큰을 검사합니다.
            string savedToken = m_AccessTokenKey;
            if (!string.IsNullOrEmpty(savedToken))
            {
                // 정석적인 HTTP 인증 방식인 "Bearer {Token}" 형식을 사용합니다.
                request.SetRequestHeader("Authorization", $"Bearer {savedToken}");
            }

            try
            {
                // 6. 서버로 실제 통신 시작 (비동기 대기)
                await request.SendWebRequest();

                // 7. 결과 판별
                if (request.result == UnityWebRequest.Result.Success)
                {
                    // 통신 성공: 서버가 보낸 JSON 데이터 반환
                    return request.downloadHandler.text;
                }
                else
                {
                    // 통신 실패: 에러 코드와 내용을 로그에 찍고 null 반환
                    Debug.LogError($"[Network] Request Failed ({request.responseCode}): {request.error}");
                    return null;
                }
            }
            catch (Exception e)
            {
                // 네트워크 단절이나 기타 예외 상황 처리
                Debug.LogError($"[Network] Exception: {e.Message}");
                return null;
            }
            finally
            {
                // 8. 메모리 해제: 통신 객체는 쓰고 나서 반드시 닫아줘야 메모리 누수가 없습니다.
                request.Dispose();
            }
        }
    }

}