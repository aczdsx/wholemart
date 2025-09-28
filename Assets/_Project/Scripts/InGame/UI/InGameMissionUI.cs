using System;
using Cysharp.Text;
using PrimeTween;
using RabbitDog;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Rendering.Universal;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;
using WholeMart.Common;

namespace WholeMart.InGame.UI
{
    public class InGameMissionUI : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text count;
        [SerializeField] private GameObject completedIcon;
        [SerializeField] private ParticleSystem achieveEffect;
        [SerializeField] private Animator animator;

        public PropType MissionPropType { get; private set; }

        private AsyncOperationHandle<Sprite> handle;

        private void OnDestroy()
        {
            if (handle.IsValid())
            {
                Addressables.Release(handle);
            }
        }

        public void Initialize(InGameMission mission)
        {
            MissionPropType = mission.PropType;
            SetThumbnailAsync(mission).Forget();
            count.SetTextFormat("{0}", mission.MissionCount - mission.CurrentCount);
            completedIcon.SetActive(false);
        }

        private async Awaitable SetThumbnailAsync(InGameMission mission)
        {
            icon.enabled = false;
            if (handle.IsValid())
            {
                Addressables.Release(handle);
            }

            handle = Addressables.LoadAssetAsync<Sprite>(mission.PropType.GetThumbnailPath());
            await handle.WaitUntilDone();
            icon.sprite = handle.Result;
            icon.enabled = true;
        }

        public void UpdateUI(InGameMission mission, int delta)
        {
            if (mission.IsComplete)
            {
                completedIcon.SetActive(true);
                count.gameObject.SetActive(false);
                count.SetTextFormat("{0}", mission.MissionCount - mission.CurrentCount);
                animator.Play("Objective_Complete");
                SoundManager.PlaySFX("sfx_ingame_mission_complete");
            }
            else
            {
                completedIcon.SetActive(false);
                count.SetTextFormat("{0}", mission.MissionCount - mission.CurrentCount);

                if (delta < 0)
                {
                    achieveEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    achieveEffect.Play();
                    animator.Play("Objective_Gain");
                    HapticPatternsHelper.PlayHardHaptic();
                    SoundManager.PlaySFX("sfx_ingame_mission_count_decrease");
                }
            }
        }

        public void OnAnimationEnd()
        {
            var group = transform.GetComponentInParent<LayoutGroup>();
            var groupRect = group.GetComponent<RectTransform>();

            var rect = GetComponent<RectTransform>();
            Tween.UISizeDelta(rect, Vector2.zero, 0.25f)
                .OnUpdate(groupRect, (target, _) => LayoutRebuilder.ForceRebuildLayoutImmediate(target))
                .OnComplete(gameObject, go => go.SetActive(false));
        }
    }
}
