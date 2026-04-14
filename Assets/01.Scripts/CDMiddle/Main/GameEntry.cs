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

        await AuthService.Login();
    }

}
