using CD.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameEntry : MonoBehaviour
{
    [SerializeField] private GameObject loginPanel; // 로그인 버튼이 있는 패널
    [SerializeField] private GameObject loadingUI;  // 로딩 알림용 패널

    private async void Start()
    {
        ShowLoading(true);
        loginPanel.SetActive(false);

        bool isServerAlive = await CheckServerStatus();

        ShowLoading(false);

        if (isServerAlive)
            loginPanel.SetActive(true);
        else
            CDLogger.LogError("서버가 응답하지 않습니다. 네트워크나 서버 상태를 확인하세요.");
    }

    private void ShowLoading(bool isShow)
    {
        if (loadingUI != null) 
            loadingUI.SetActive(isShow);
    }

    private async UniTask<bool> CheckServerStatus()
    {
        try 
        {
            string json = await NetworkManager.Instance.RequestAsync("/ping", HttpMethod.GET);
            return json != null;
        }
        catch
        {
            return false;
        }
    }
}