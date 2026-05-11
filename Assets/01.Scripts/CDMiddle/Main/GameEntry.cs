using CD.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameEntry : MonoBehaviour
{
    [SerializeField] private GameObject m_LoginPanel; // 로그인 버튼이 있는 패널
    [SerializeField] private GameObject m_LoadingUI;  // 로딩 알림용 패널

    private async void Start()
    {
        ShowLoading(true);
        m_LoginPanel.SetActive(false);

        bool isServerAlive = await CheckServerStatus();

        ShowLoading(false);

        if (isServerAlive)
            m_LoginPanel.SetActive(true);
        else
            CDLogger.LogError("서버가 응답하지 않습니다. 네트워크나 서버 상태를 확인하세요.");
    }

    private void ShowLoading(bool _isShow)
    {
        if (m_LoadingUI != null) 
            m_LoadingUI.SetActive(_isShow);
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