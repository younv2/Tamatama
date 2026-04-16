using CD.Core;
using UnityEngine;

public class LoginPanel : MonoBehaviour
{
    [SerializeField] private CDButton m_GuestLoginBtn;

    private string m_RefreshToken = "";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_GuestLoginBtn.AddOnClickCallback((_) => OnClickGuestLogin());

        m_RefreshToken = PlayerPrefs.GetString("RefreshToken");
        if(m_RefreshToken != null && !string.IsNullOrEmpty(m_RefreshToken))
            AutoLoginWithToken();
            
    }

    public async void OnClickGuestLogin()
    {
        gameObject.SetActive(false);

        bool result = await AuthService.Login();
        if(result)
            await SceneLoader.Instance.LoadSceneAsync("02.Main");
        else
            gameObject.SetActive(true);
    }

    public async void AutoLoginWithToken()
    {
        gameObject.SetActive(false);

        bool result = await AuthService.Login(m_RefreshToken);
        if(result)
            await SceneLoader.Instance.LoadSceneAsync("02.Main");
        else
            gameObject.SetActive(true);
    }
}
