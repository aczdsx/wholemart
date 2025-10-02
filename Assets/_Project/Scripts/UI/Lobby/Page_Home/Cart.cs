using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Text;
using PrimeTween;
using R3;
using SRF;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using Random = UnityEngine.Random;
using WholeMart.Common;
using WholeMart.InGame.Prop;

namespace WholeMart.UI
{

    public enum CartAnimationType
    {
        Cart_Eat,
        Cart_Touch
    }
    
    public class TweenDisposer : IDisposable
    {
        private Tween tween;
        public TweenDisposer(Tween tween)
        {
            this.tween = tween;
        }

        public void Dispose()
        {
            if (tween.isAlive)
            {
                tween.Stop();
            }
        }
    }

    public class Cart : MonoBehaviour
    {
        [Serializable]
        public class DifficultyMaterialDict : SerializableDictionary<Difficulty, Material> { }

        [SerializeField] private DifficultyMaterialDict difficultyMaterials;

        [SerializeField] private AnimationClip cartEatClip;
        [SerializeField] private PlayableDirector playableDirector;
        [SerializeField] private SkinnedMeshRenderer handleDifficultyMeshRenderer;
        [SerializeField] private SkinnedMeshRenderer difficultyMeshRenderer;
        [SerializeField] private TMP_Text difficultyText;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private Collider propSrcCollider;
        [SerializeField] private Collider propDestCollider;
        [SerializeField] private AnimationEventHandler animationEventHandler;

        private bool _isClearAnimationRunning = false;
        private DisposableBag _disposableBag;

        private void Awake()
        {
            animationEventHandler.OnEvent += OnAnimationTriggerFired;
            _disposableBag.Clear();
        }

        private void OnDestroy()
        {
            animationEventHandler.OnEvent -= OnAnimationTriggerFired;
            _disposableBag.Dispose();
        }

        public void OnCartTouched()
        {
            if (_isClearAnimationRunning)
                return;

            // 터치 애니메이션 플레이
            PlayCartTouch();
            SoundManager.StopSFX("sfx_cart_touch"); // 터치 사운드 재생 (필요시)
            SoundManager.PlaySFX("sfx_cart_touch"); // 터치 사운드 재생 (필요시)
        }

        private void PlayCartEat()
        {
            PlayTimeline(CartAnimationType.Cart_Eat);
        }

        private void PlayCartTouch()
        {
            PlayTimeline(CartAnimationType.Cart_Touch);
        }

        private void PlayTimeline(CartAnimationType animationType)
        {
            if (playableDirector != null)
            {
                PlayTimelineGroup(animationType.ToString());
            }
            else
            {
                Debug.LogWarning($"PlayableDirector is not assigned in the Inspector!");
            }
        }

        private void PlayTimelineGroup(string groupName)
        {
            if (playableDirector == null || playableDirector.playableAsset == null)
            {
                Debug.LogWarning("PlayableDirector or PlayableAsset is null!");
                return;
            }

            var timeline = playableDirector.playableAsset as TimelineAsset;
            if (timeline == null)
            {
                Debug.LogWarning("PlayableAsset is not a TimelineAsset!");
                return;
            }

            // 모든 Root 트랙을 비활성화하고 지정된 그룹만 활성화
            EnableTracksByGroup(timeline, groupName);

            // Timeline 재생
            playableDirector.Play(timeline, DirectorWrapMode.None);
        }

        private void EnableTracksByGroup(TimelineAsset timeline, string groupName)
        {
            bool foundGroup = false;

            foreach (var track in timeline.GetRootTracks())
            {
                if (track != null)
                {
                    // Root 트랙 이름이 그룹 이름으로 시작하는지 확인
                    if (track.name.StartsWith(groupName))
                    {
                        track.muted = false;
                        foundGroup = true;
                        Debug.Log($"Enabled root track: {track.name}");
                    }
                    else
                    {
                        // 다른 그룹의 트랙은 비활성화
                        track.muted = true;
                    }
                }
            }

            if (!foundGroup)
            {
                Debug.LogWarning($"No root tracks found for group: {groupName}");
            }
        }

        public void OnAnimationTriggerFired(string triggerName)
        {
            if (triggerName == "CartOut")
            {
                var stageId = UserDataManager.Instance.GetStageData().NextStage;
                SetLevel(stageId);
            }

            if (triggerName == "CartAnimationEnd")
            {
                // 클리어 애니메이션이 끝났을 때 터치 활성화
                _isClearAnimationRunning = false;
            }
        }

        public void SetLevel(int level)
        {
            var currentStageInfo = SpecDataManager.Instance.SpecStageInfo.Get(level);
            difficultyMeshRenderer.material = difficultyMaterials[currentStageInfo.Difficulty];
            var handleMaterials = handleDifficultyMeshRenderer.materials;
            handleMaterials[0] = difficultyMaterials[currentStageInfo.Difficulty];
            handleDifficultyMeshRenderer.materials = handleMaterials;
            levelText.SetText(currentStageInfo.DisplayStageId);
            
            if (currentStageInfo.difficulty < Difficulty.Hard)
            {
                difficultyText.gameObject.SetActive(false);
            }
            else
            {
                difficultyText.gameObject.SetActive(true);
                difficultyText.SetText(currentStageInfo.Difficulty.ToLocalizedString() ?? "Normal");
            }
        }

        public async Awaitable RunClearAnimationAsync(CancellationToken token)
        {
            // animationClip.events;
            _isClearAnimationRunning = true;
            var clearStageId = UserDataManager.Instance.GetStageData().ClearedStage;
            var props = CreateProps(clearStageId);

            var srcBounds = propSrcCollider.bounds;
            var propDropTime = 0.75f;
            var animEvent = cartEatClip.events.FirstOrDefault(x => x.stringParameter == "sfx_slider_fill");
            var cartEatDuration = animEvent?.time ?? 1f;
            var count = props.Count;
            var interval = count <= 1 ? 0f : cartEatDuration / (count - 1);

            for (var i = 0; i < props.Count; i++)
            {
                var prop = props[i];
                // Randomly position props within the collider bounds
                var srcPos = new Vector3(
                    Random.Range(srcBounds.min.x, srcBounds.max.x),
                    Random.Range(srcBounds.min.y, srcBounds.max.y),
                    Random.Range(srcBounds.min.z, srcBounds.max.z));
                prop.transform.position = srcPos;
                // Set rotation and scale
                prop.transform.rotation = Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360));
                var destBounds = propDestCollider.bounds;

                prop.gameObject.SetActive(true);
                var destPos = new Vector3(
                    Random.Range(destBounds.min.x, destBounds.max.x),
                    Random.Range(destBounds.min.y, destBounds.max.y),
                    Random.Range(destBounds.min.z, destBounds.max.z));
                // 균일 간격으로 떨어지도록 딜레이 설정 (0 ~ maxDelay)
                var delay = i * interval;
                _disposableBag.Add(new TweenDisposer(Tween.PositionX(prop.transform, destPos.x, propDropTime, Ease.Linear, startDelay: delay)));
                _disposableBag.Add(new TweenDisposer(Tween.PositionY(prop.transform, destPos.y, propDropTime, Ease.InQuad, startDelay: delay)));
                _disposableBag.Add(new TweenDisposer(Tween.PositionZ(prop.transform, destPos.z, propDropTime, Ease.Linear, startDelay: delay)));
                var rot = Quaternion.Euler(new Vector3(Random.Range(180, 360), Random.Range(180, 360), 0));
                _disposableBag.Add(new TweenDisposer(Tween.RotationAtSpeed(prop.transform, rot, propDropTime, Ease.Linear, startDelay: delay)));
                var scale = prop.transform.localScale;
                _disposableBag.Add(new TweenDisposer(Tween.Scale(prop.transform, scale * 0.5f, propDropTime, Ease.OutCirc, startDelay: delay).OnComplete(prop, p =>
                {
                    HapticPatternsHelper.PlaySoftHaptic();
                    Destroy(p.gameObject);
                })));
            }

            await Awaitable.WaitForSecondsAsync(propDropTime, token);
            if (token.IsCancellationRequested)
            {
                return;
            }
            PlayCartEat();
            await Awaitable.WaitForSecondsAsync(cartEatDuration + 1, token);
        }

        private List<InGameNormalProp> CreateProps(int level)
        {
            var allProps = new List<InGameNormalProp>();
            var stageInfo = SpecDataManager.Instance.SpecStageInfo.Get(level);
            var missionIndexList = stageInfo.MissionIndexList;
            for (var i = 0; i < stageInfo.StagePropList.Count; i++)
            {
                var isMissionProp = false;
                for (var j = 0; j < missionIndexList.Length; j++)
                {
                    if (i == missionIndexList[j])
                    {
                        isMissionProp = true;
                        break;
                    }
                }
            
                if (!isMissionProp)
                    continue;
            
                var stageProp = stageInfo.StagePropList[i];
                GameObject go = PropLoader.Instance.GetPropPrefab(stageProp.propType);
                for (var j = 0; j < stageProp.propCount; j++)
                {
                    GameObject gameObj = Instantiate(go, transform);
                    gameObj.name = ZString.Format("Prop_{0}_{1}", stageProp.propType, j);
                    var prop = gameObj.GetComponent<InGameNormalProp>();
                    prop.gameObject.SetActive(false); // Initially deactivate props
                    // prop.SetPropData(stageProp.propType);
                    prop.DisablePhysics();
                    prop.gameObject.SetLayerRecursive(LayerMask.NameToLayer("Cart"));
                    allProps.Add(prop);
                }
            }

            return allProps;
        }
    }

}
