using System;
using UnityEngine;
using WholeMart.Common;
using WholeMart.InGame.Prop;
using WholeMart.Pool;

namespace WholeMart.InGame.Effect
{
    public class InGamePropMerger : MonoBehaviour
    {
        [SerializeField] private Animator mergerAnimation;
        [SerializeField] private Transform[] mergeObjRoots;

        private bool isAnimationRunning = false;
        private InGameNormalProp left, right, center;

        public async Awaitable PlayMergerAnimation(InGameNormalProp[] mergedProps)
        {
            (left, center, right) = (mergedProps[0], mergedProps[1], mergedProps[2]);
            left.transform.SetParent(mergeObjRoots[0]);
            left.transform.localPosition = Vector3.zero;
            center.transform.SetParent(mergeObjRoots[1]);
            center.transform.localPosition = Vector3.zero;
            right.transform.SetParent(mergeObjRoots[2]);
            right.transform.localPosition = Vector3.zero;
            mergerAnimation.Play("TripleMatch");
            isAnimationRunning = true;
            while (isAnimationRunning)
            {
                await Awaitable.NextFrameAsync();
            }
        }

        public void OnMergeAnimation()
        {
            HapticPatternsHelper.PlayHardHaptic();
            isAnimationRunning = false;
        }

        public void OnMergerAnimationCompleteCallback()
        {
            left.gameObject.SetActive(false);
            right.gameObject.SetActive(false);
            center.gameObject.SetActive(false);
            left.transform.SetParent(null);
            right.transform.SetParent(null);
            center.transform.SetParent(null);
            var pool = GameObjectPoolManager.GetPool<InGamePropMerger>(GameObjectPoolType.InGamePropMerger);
            pool.Return(this);
        }
    }
}
