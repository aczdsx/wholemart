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
            DONE = 0,
            LOCK,
            COMING_SOON
        }

        [SerializeField] private SimpleSwapper[] swappers;
        [SerializeField] private Transform prefabRoot;
        [SerializeField] private TMP_Text txtTitle;
        [SerializeField] private TMP_Text txtStartStage;
        [SerializeField] private BMButton button;
        [SerializeField] private bool needToPlayOpenAnimation = false;

        private Animator anim;

        public SpecPack Spec { get; private set; }

        private AsyncOperationHandle<GameObject> loadedHandle;

        public void SetData(SpecPack spec)
        {
            Spec = spec;
            CachedGo.SetActive(false);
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

            PackStatus status;
            if (isComingSoon) status = PackStatus.COMING_SOON;
            else if (isDone) status = PackStatus.DONE;
            else status = PackStatus.LOCK;

            swappers.Swap(SimpleSwapType.Custom_0 + (int)status);
            button.interactable = status == PackStatus.DONE;

            var theme = Spec.theme;
            LoadPackPrefab(theme, status).Forget();

            txtTitle.text = $"PropTheme_{Spec.theme}".Localize();
            txtStartStage.text = "LobbyPack_Level".Localize(Spec.stage_end + 1);
        }

        private async Awaitable LoadPackPrefab(PackTheme theme, PackStatus status)
        {
            if (loadedHandle.IsValid())
            {
                loadedHandle.Release();
            }

            string address;
            if (status == PackStatus.COMING_SOON)
            {
                address = $"Prefabs/UI/Lobby/Pack/UI_Pack_Default.prefab";
            }
            else
            {
                address = $"Prefabs/UI/Lobby/Pack/UI_Pack_{theme}.prefab";
            }

            var handle = Addressables.InstantiateAsync(address, prefabRoot);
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
            if (loadedHandle.IsValid())
            {
                loadedHandle.Release();
            }
        }
    }
}
