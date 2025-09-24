using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using RabbitDog.Utility;
using UnityEngine;

namespace RabbitDog.UIManagements
{
    public class SceneLoading : CachedMonoBehaviour
    {
        private static string currentSceneName;
        private static string nextSceneName;
        private static object nextSceneData;
        private static ISceneTransition transition;
        private static object viewOption;
        [SerializeField] private SceneLoadingView view;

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
        public static async Awaitable GoToNextScene(string nextScene, object viewOption, object nextSceneData = null, ISceneTransition transition = null)
        {
            // transition 연출 진행중 다른 씬으로 넘어가는 것을 방지하기 위해
            SceneUILayerManager.Instance.isSceneChanging = true;
            if (transition == null)
            {
                transition = new SceneTransition_Instant();
            }

            currentSceneName = SceneUILayerManager.Instance.CurrentSceneName;

            SceneLoading.transition = transition;
            await transition.FadeInAsync();
            nextSceneName = nextScene;
            SceneLoading.nextSceneData = nextSceneData;
            SceneLoading.viewOption = viewOption;
            SceneUILayerManager.Instance.ChangeScene("SceneLoading");
        }

        public void Awake()
        {
            if (view == null)
                return;
            view.SetViewOption(viewOption);
        }

        public void Start()
        {
            StartAsync().Forget();
        }

        private async Awaitable StartAsync()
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
            transition.FadeOutAsync().Forget();
            ClearData();
        }

        private void ClearData()
        {
            currentSceneName = null;
            nextSceneName = null;
            nextSceneData = null;
            transition = null;
        }
    }
}
