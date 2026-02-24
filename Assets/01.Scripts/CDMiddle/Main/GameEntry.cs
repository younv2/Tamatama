/*
 게임의 시작점
*/

using CD.Core;
using UnityEngine;

public class GameEntry : MonoBehaviour
{
    private async void Start()
    {
        await SoundManager.Instance.InitAsync();

        await CameraManager.Instance.InitAsync();

        await SafeAreaManager.Instance.InitAsync();

        await UIManager.Instance.InitAsync();
    }

}
