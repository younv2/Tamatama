using CD.Core;
using UnityEngine;

public class LoginPanel : MonoBehaviour
{
    [SerializeField] private CDButton m_GuestLoginBtn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_GuestLoginBtn.AddOnClickCallback((_) => OnClickLogin());
    }

    public async void OnClickLogin()
    {
        gameObject.SetActive(false);

        await AuthService.Login();

        await SceneLoader.Instance.LoadSceneAsync("02.Main");
    }
}
