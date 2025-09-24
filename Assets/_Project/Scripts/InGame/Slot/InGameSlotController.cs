using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using PrimeTween;
using R3;
using RabbitDog.Utility;
using UnityEngine;
using UnityEngine.Pool;
using WholeMart.InGame.Effect;
using WholeMart.InGame.Prop;
using WholeMart.InGame.State;
using WholeMart.Pool;

namespace WholeMart.InGame.Slot
{
    public class InGameSlotController : MonoBehaviour
    {
        [SerializeField] private InGameSlot[] slots;
        [SerializeField] private int topPropsCount = 5;

        private bool isInitialized = false;
        private InGameContext _context;
        private List<InGameNormalProp> _propsInSlot = new();

        public int MaxSlotCount => slots.Length;
        private float minSlotPosY = 0f;

        public InGameSlot GetSlot(int index)
        {
            if (index < 0 || index >= MaxSlotCount)
            {
                Debug.LogError($"Invalid slot index: {index}. Valid range is 0 to {MaxSlotCount - 1}.");
                return null;
            }

            return slots[index];
        }

        public void Initialize(InGameContext context)
        {
            isInitialized = true;
            minSlotPosY = transform.position.y;
            _context = context;
            _context.Events.OnPropClicked.Subscribe(this, (arg, self) => self.OnPropSelected(arg)).AddTo(ref _context.DisposableBag);
            _context.Events.OnPropSlotted.Subscribe(this, (_, self) => self.OnPropSlotted().Forget()).AddTo(ref _context.DisposableBag);
        }

        public void Reset(bool isFromDestroy)
        {
            isInitialized = false;
            _context = null;
            if (!isFromDestroy)
                transform.position = new Vector3(transform.position.x, minSlotPosY, transform.position.z);
            _propsInSlot.Clear();
        }

        private float elapsedTime = 0f;
        private void Update()
        {
            if (!isInitialized || InGameManager.Instance.CurrentFlowState is not FlowStateInGamePlay)
                return;

            elapsedTime -= Time.deltaTime;
            if (elapsedTime > 0f)
                return;

            elapsedTime = 0.5f;

            var maxPropY = minSlotPosY;
            var allProps = _context.AllProps;

            // 유효한 프롭들의 Y 좌표를 수집
            using var _ = ListPool<float>.Get(out var propYPositions);
            for (var i = 0; i < allProps.Count; i++)
            {
                InGameNormalProp prop = allProps[i];
                if (!prop.IsInField || prop.IsDestroyed)
                    continue;

                propYPositions.Add(prop.transform.position.y);
            }

            if (propYPositions.Count > 0)
            {
                // Y 좌표를 내림차순으로 정렬
                propYPositions.Sort((a, b) => b.CompareTo(a));

                // 상위 n개의 평균 계산
                int count = Mathf.Min(topPropsCount, propYPositions.Count);
                float sum = 0f;
                for (int i = 0; i < count; i++)
                {
                    sum += propYPositions[i];
                }

                maxPropY = sum / count;
            }

            maxPropY += 2f;
            transform.position = new Vector3(transform.position.x, maxPropY, transform.position.z);


            // 마지막 슬롯이 채워지기 직전이면 경고 애니메이션 재생
            slots[^1].PlayWarningAnimation(_propsInSlot.Count(x => x.IsSlotted) == (slots.Length - 1));
        }

        private void OnPropSelected(PropBase p)
        {
            if (p is not InGameNormalProp prop)
                return;

            if (!prop.IsInField)
                return;

            if (_propsInSlot.Count >= slots.Length)
            {
                bool isRemoved = false;
                for (int i = 0; i < _propsInSlot.Count;)
                {
                    if (_propsInSlot[i].IsDestroyed)
                    {
                        _propsInSlot.RemoveAt(i);
                        isRemoved = true;
                        continue;
                    }

                    i++;
                }

                if (!isRemoved)
                {
                    return;
                }

                for (var i = 0; i < _propsInSlot.Count; i++)
                {
                    _propsInSlot[i].MoveToSlot(i);
                }
            }

            // slottedProps에 prop을 추가하는데 같은 PropType이 있다면 그 뒤에 추가한다.
            var isAdded = false;
            for (int i = _propsInSlot.Count - 1; i >= 0; i--)
            {
                if (_propsInSlot[i].IsDestroyed)
                    continue;

                if (_propsInSlot[i].PropType == prop.PropType)
                {
                    _propsInSlot.Insert(i + 1, prop);
                    isAdded = true;
                    break;
                }
            }

            if (!isAdded)
            {
                _propsInSlot.Add(prop);
            }

            for (var i = 0; i < _propsInSlot.Count; i++)
            {
                _propsInSlot[i].MoveToSlot(i);
            }
        }

        private async Awaitable OnPropSlotted()
        {
            var isChanged = false;

            for (var i = 0; i < _propsInSlot.Count;)
            {
                if (i + 2 >= _propsInSlot.Count)
                    break;

                PropType propType = _propsInSlot[i].PropType;
                // 같은 PropType이 연속으로 3개 있는지 확인
                if (propType != _propsInSlot[i + 1].PropType || propType != _propsInSlot[i + 2].PropType ||
                    !_propsInSlot[i].IsSlotted || !_propsInSlot[i + 1].IsSlotted || !_propsInSlot[i + 2].IsSlotted)
                {
                    i++;
                    continue;
                }

                var arr = ArrayPool<InGameNormalProp>.Shared.Rent(3);

                for (var j = 0; j < 3; j++)
                {
                    arr[j] = _propsInSlot[i + j];
                    arr[j].Merge();
                }

                var pool = GameObjectPoolManager.GetPool<InGamePropMerger>(GameObjectPoolType.InGamePropMerger);
                var merger = pool.Get(slots[i+1].transform);
                merger.transform.position = slots[i + 1].PropRootTransform.position;
                merger.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                _context.EventPublisher.PropMergedSubject?.OnNext(arr);
                slots[i].PlayMergeAnimation();
                slots[i + 1].PlayMergeAnimation();
                await merger.PlayMergerAnimation(arr);
                for (int j = 0; j < 3; j++)
                {
                    if (_propsInSlot.Remove(arr[j]))
                    {
                        isChanged = true;
                    }
                }
                ArrayPool<InGameNormalProp>.Shared.Return(arr);
            }

            if (isChanged)
            {
                for (var i = 0; i < _propsInSlot.Count; i++)
                {
                    _propsInSlot[i].MoveToSlot(i);
                }
            }
        }

        public bool IsSlotFull()
        {
            if (_propsInSlot.Count != slots.Length)
                return false;

            foreach (InGameNormalProp prop in _propsInSlot)
            {
                if (!prop.IsSlotted)
                {
                    return false;
                }
            }

            return true;
        }

        public async Awaitable RunClearAllSlotsAsync()
        {
            bool isCleared = false;
            // clear animation
            var pool = await GameObjectPoolManager.GetPoolAsync<Transform>(GameObjectPoolType.InGameContinueCleaner);
            var cleanerGo = pool.Get(transform);
            cleanerGo.transform.localPosition = Vector3.zero;
            var child = cleanerGo.transform.GetChild(0);
            var moveDistance = Mathf.Abs(2 * child.localPosition.x);
            var poppedIndex = -1;
            var position = child.position;
            SoundManager.PlaySFX("sfx_ingame_continue");
            Tween.PositionX(child.transform, position.x + moveDistance, 2.5f, Ease.Linear)
                .OnUpdate(this, (self, tween) =>
                {
                    var currentIndex = -1;
                    for (var i = self.slots.Length - 1; i >= 0; i--)
                    {
                        if (child.transform.position.x > self.slots[i].transform.position.x - 0.5f)
                        {
                            currentIndex = i;
                            break;
                        }
                    }

                    while (poppedIndex != currentIndex && poppedIndex < self._propsInSlot.Count)
                    {
                        poppedIndex++;
                        var prop = self._propsInSlot[poppedIndex];
                        _ = prop.PopFromSlot();
                        SoundManager.PlaySFX("sfx_ingame_prop_click");
                    }
                })
                .OnComplete(() =>
                {
                    _propsInSlot.Clear();
                    isCleared = true;
                    pool.Return(cleanerGo);
                    GameObjectPoolManager.ReleasePool(pool).Forget();
                });

            while (!isCleared)
            {
                await Awaitable.NextFrameAsync();
            }
        }

        public bool IsAbleToPopLastSlottedProp()
        {
            if (_propsInSlot.Count == 0)
                return false;

            for (var i = _propsInSlot.Count - 1; i >= 0; i--)
            {
                var prop = _propsInSlot[i];
                if (prop.IsDestroyed)
                {
                    continue;
                }

                return prop.IsSlotted;
            }

            return false;
        }

        public InGameNormalProp PopLastSlottedProp()
        {
            InGameNormalProp willPopProp = null;
            for (var i = _propsInSlot.Count - 1; i >= 0; i--)
            {
                var prop = _propsInSlot[i];
                if (prop.IsDestroyed)
                {
                    continue;
                }

                if (prop.IsSlotted)
                {
                    willPopProp = prop;
                    _propsInSlot.RemoveAt(i);
                    if (i == slots.Length - 1)
                    {
                        slots[i].PlayIdleAnimation();
                    }
                }
                break;
            }

            if (willPopProp == null)
            {
                return null;
            }

            for (var i = 0; i < _propsInSlot.Count; i++)
            {
                _propsInSlot[i].MoveToSlot(i);
            }

            return willPopProp;
        }

        public void RemovePropFromSlot(InGameNormalProp vacuumedProp)
        {
            bool isRemoved = false;
            for (var i = 0; i < _propsInSlot.Count; i++)
            {
                if (_propsInSlot[i] == vacuumedProp)
                {
                    _propsInSlot.RemoveAt(i);
                    isRemoved = true;
                    break;
                }
            }

            if (!isRemoved)
                return;

            for (var i = 0; i < _propsInSlot.Count; i++)
            {
                _propsInSlot[i].MoveToSlot(i);
            }
        }

        public List<InGameNormalProp> GetHintableProps()
        {
            if (_propsInSlot.Count > MaxSlotCount - 2) // 한칸 남았을 때
            {
                var targets = _propsInSlot
                    .GroupBy(x => x.PropType)
                    .Where(g => g.Count() == 2).ToListFromPool();
                _context.GlobalRandom.Shuffle(targets);
                if (targets.Count == 0)
                {
                    ListPool<IGrouping<PropType, InGameNormalProp>>.Release(targets);
                    return null;
                }

                var hintTargets = targets[0].ToList();
                ListPool<IGrouping<PropType, InGameNormalProp>>.Release(targets);
                if (!_context.FindRandomTargetsInField(hintTargets[0].PropType, 1, hintTargets))
                {
                    return null;
                }

                return hintTargets;
            }
            else if (_propsInSlot.Count > MaxSlotCount - 3) // 두칸 남았을 때
            {
                var hintTargets = new List<InGameNormalProp>();
                var target = _propsInSlot[_context.GlobalRandom.Next(_propsInSlot.Count)];
                hintTargets.Add(target);
                if (!_context.FindRandomTargetsInField(target.PropType, 2, hintTargets))
                {
                    return null;
                }

                return hintTargets;
            }

            return _context.GetAbleToTargetProps(1);
        }
    }
}
