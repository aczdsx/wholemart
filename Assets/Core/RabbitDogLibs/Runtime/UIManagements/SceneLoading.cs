using System.Collections.Generic;
using RabbitDog.Utility;
using UnityEngine;

namespace RabbitDog.UIManagements
{
    public abstract class SceneLoading : UILayer
    {
        private static string currentSceneName;
        private static string nextSceneName;
        private static object nextSceneData;

        public delegate Awaitable SceneLoadedAsyncTask(string prevScene, string nextScene, object defaultUIData);

        private static List<SceneLoadedAsyncTask> startChangeSceneAsyncTasks = new ();

        public static event SceneLoadedAsyncTask OnStartChangeScene
        {
            add => startChangeSceneAsyncTasks.Add(value);
            remove => startChangeSceneAsyncTasks.Remove(value);
        }

        /// <summary>
        /// 무거운 씬간 전환시 사용, 전환 중간에 가벼운 씬을 둠으로써 무거운 씬2개가 동시에 떠서 메모리가 부족해지는 것을 방지
        /// </summary>
        /// <param name="nextScene"></param>
        /// <param name="nextSceneData"></param>
        /// <param name="transition"></param>
        public static void GoToNextScene(string nextScene, object nextSceneData = null)
        {
            // transition 연출 진행중 다른 씬으로 넘어가는 것을 방지하기 위해
            SceneUILayerManager.Instance.isSceneChanging = true;
            currentSceneName = SceneUILayerManager.Instance.CurrentSceneName;
            nextSceneName = nextScene;
            SceneLoading.nextSceneData = nextSceneData;
            SceneUILayerManager.Instance.ChangeScene("SceneLoading");
        }

        protected internal override void OnPreEnter(object param)
        {
            EnterAsync().Forget();
        }

        private async Awaitable EnterAsync()
        {
            await Awaitable.NextFrameAsync();
            var allTasks = new Awaitable[startChangeSceneAsyncTasks.Count];
            for (var i = 0; i < startChangeSceneAsyncTasks.Count; i++)
            {
                allTasks[i] = startChangeSceneAsyncTasks[i].Invoke(currentSceneName, nextSceneName, nextSceneData);
            }

            await allTasks.WhenAll();
            SceneUILayerManager.SceneLoadAsyncOperationWrapper wrapper = SceneUILayerManager.Instance.ChangeScene(nextSceneName, nextSceneData);
            wrapper.Completed += OneTimeCheckSceneLoaded;
        }

        private void OneTimeCheckSceneLoaded()
        {
            ClearData();
        }

        private void ClearData()
        {
            currentSceneName = null;
            nextSceneName = null;
            nextSceneData = null;
        }
    }
}
