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
        await ResourcesSystem.Instance.InitAsync();

        await SoundManager.Instance.InitAsync();

        await UIManager.Instance.InitAsync();

        await SaveManager.Instance.InitAsync(); // 설정 먼저 준비

        await DataManager.Instance.InitAsync(); // 데이터 로드

        await TimeManager.Instance.InitAsync();

        await HatchSystem.Instance.InitAsync(); // 데이터가 준비된 후 타이머 시작
    }

}
