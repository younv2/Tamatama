/*
 게임의 시작점
*/

using CD.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameEntry : MonoBehaviour
{
    private async void Start()
    {
        await SoundManager.Instance.InitAsync();

        await UIManager.Instance.InitAsync();

        await DataManager.Instance.InitAsync();

        await TimeManager.Instance.InitAsync();

        await SaveManager.Instance.InitAsync();

        await HatchSystem.Instance.InitAsync();
    }

}
