using CD.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameEntry : MonoBehaviour
{
    [SerializeField] private GameObject loginPanel; // 로그인 버튼이 있는 패널
    [SerializeField] private GameObject loadingUI;  // 로딩 알림용 패널

    private async void Start()
    {
        // 1. 시작하자마자 로딩 표시
        ShowLoading(true);
        loginPanel.SetActive(false);

        // 2. 서버 살아있는지 체크
        bool isServerAlive = await CheckServerStatus();

        // 3. 체크 끝났으니 로딩 끄기
        ShowLoading(false);

        if (isServerAlive)
        {
            // 서버 살아있을 때만 로그인 버튼 보여줌
            loginPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("서버가 응답하지 않습니다. 네트워크나 서버 상태를 확인하세요.");
            // 여기에 '서버 점검 중' 팝업 같은 걸 띄우면 완벽합니다.
        }
    }

    private void ShowLoading(bool isShow)
    {
        if (loadingUI != null) loadingUI.SetActive(isShow);
    }

    private async UniTask<bool> CheckServerStatus()
    {
        try 
        {
            string json = await NetworkManager.Instance.RequestAsync("/ping", "GET");
            return json != null;
        }
        catch
        {
            return false;
        }
    }
    
    // 이 함수를 로그인 버튼의 OnClick에 연결하세요!
    public async void OnClickLogin()
    {
        loginPanel.SetActive(false);
        ShowLoading(true);

        await AuthService.Login();

        ShowLoading(false);
    }
}