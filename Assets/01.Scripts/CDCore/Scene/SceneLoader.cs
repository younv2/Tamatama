/*
    SceneLoader v0.1
    기능: 씬 전환 및 로딩 씬 제어
    Todo: 
*/

using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CD.Core
{
    public class SceneLoader : Singleton<SceneLoader>
    {
        public float Progress { get; private set; }

        public async UniTask LoadSceneAsync(string _sceneName)
        {
            if (string.IsNullOrEmpty(_sceneName))
                return;

            AsyncOperation op = SceneManager.LoadSceneAsync(_sceneName);
            await op.ToUniTask();

            CDLogger.Log($"{_sceneName} 씬 로드 완료!",CDLogType.System);
        }
        public async UniTask LoadSceneWithLoadingScene(string _sceneName, string _loadingSceneName)
        {
            if (string.IsNullOrEmpty(_sceneName))
                return;

            await SceneManager.LoadSceneAsync(_loadingSceneName).ToUniTask();

            var op = SceneManager.LoadSceneAsync(_sceneName);
            op.allowSceneActivation = false;

            while (op.progress < 0.9f)
            {
                Progress = op.progress / 0.9f;
                await UniTask.Yield();
            }

            op.allowSceneActivation = true;
            await op.ToUniTask();
        }
    }

}
