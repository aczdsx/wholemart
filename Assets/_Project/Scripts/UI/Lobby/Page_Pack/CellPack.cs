using System;
using System.Collections.Generic;
using RabbitDog;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using WholeMart.Common;

namespace WholeMart.UI
{
    public class CellPack : CachedMonoBehaviour
    {
        public enum PackStatus
        {
            DONE,
            ACTIVE,
            LOCK,
            COMING_SOON
        }

        [Serializable]
        public class TargetGameObject
        {
            public PackStatus status;
            public GameObject root;
            public Transform imageRoot;
        }

        [SerializeField] private TargetGameObject[] gameObjects;
        [SerializeField] private List<TMP_Text> txtTitle;
        [SerializeField] private BMSlider sliderGauge;
        [SerializeField] private TMP_Text txtStartStage;
        [SerializeField] private BMButton button;
        [SerializeField] private bool needToPlayOpenAnimation = false;

        private Animator anim;

        public SpecPack Spec { get; private set; }

        private AsyncOperationHandle<GameObject> loadedHandle;

        public void SetData(SpecPack spec)
        {
            Spec = spec;

            UpdateView();
        }

        public void OnClick()
        {
            if (anim == null)
                return;
            anim.Play("Pack_touch_ani", 0, 0f);
        }

        private void UpdateView()
        {
            var clearedStage = UserDataManager.Instance.GetStageData().ClearedStage;
            var clearedNextStage = clearedStage + 1;

            bool isComingSoon = Spec.coming_soon == 1;
            bool isDone = clearedNextStage > Spec.stage_end;
            bool isActive = Spec.stage_start <= clearedNextStage && clearedNextStage <= Spec.stage_end;
            bool isLock = clearedNextStage < Spec.stage_start;

            PackStatus status;
            if (isComingSoon) status = PackStatus.COMING_SOON;
            else if (isDone) status = PackStatus.DONE;
            else if (isActive) status = PackStatus.LOCK;
            else status = PackStatus.LOCK;

            button.interactable = status == PackStatus.DONE;

            for (int i = 0; i < gameObjects.Length; i++)
            {
                var go = gameObjects[i];
                bool isActiveGo = go.status == status;
                go.root.SetActive(isActiveGo);
            }

            var theme = Spec.theme;
            LoadPackPrefab(theme, status).Forget();

            var txt = $"PropTheme_{Spec.theme}".Localize();
            for (int i = 0; i < txtTitle.Count; i++)
            {
                txtTitle[i].text = txt;
            }

            txtStartStage.text = "LobbyPack_Level".Localize(Spec.stage_end + 1);

            if (isActive)
            {
                sliderGauge.SetValue(clearedNextStage - Spec.stage_start, Spec.stage_end - Spec.stage_start + 1);
            }
        }

        private async Awaitable LoadPackPrefab(PackTheme theme, PackStatus status)
        {
            if (loadedHandle.IsValid())
            {
                loadedHandle.Release();
            }

            TargetGameObject target = null;
            for (var i = 0; i < gameObjects.Length; i++)
            {
                if (target == null && gameObjects[i].status == status)
                {
                    target = gameObjects[i];
                }
            }

            if (status == PackStatus.COMING_SOON)
                return;

            var handle = Addressables.InstantiateAsync($"Prefabs/UI/Lobby/Pack/UI_Pack_{theme}.prefab", target.imageRoot);
            loadedHandle = handle;
            await handle.WaitUntilDone();

            if (!handle.IsValid())
            {
                // Destroy(handle.Result);
                return;
            }

            var go = handle.Result;
            var pack = go.GetComponent<PackObject>();
            if (status != PackStatus.DONE)
                pack.SetDimmed();
            else
            {
                pack.SetNormal();
                anim = pack.GetComponent<Animator>();
            }

            go.SetActive(true);

            if (needToPlayOpenAnimation)
            {
                if (anim != null)
                    anim.Play("Pack_open_ani", 0, 0);
            }
        }

        private void OnDisable()
        {
            for (var i = 0; i < gameObjects.Length; i++)
            {
                if (gameObjects[i].imageRoot == null)
                    continue;

                var child = gameObjects[i].imageRoot.childCount > 0 ? gameObjects[i].imageRoot.GetChild(0) : null;
                if (child != null)
                {
                    Destroy(child.gameObject);
                }
            }
        }
    }
}
