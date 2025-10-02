using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Text;
using UnityEngine;
using UnityEngine.Pool;
using WholeMart.Common;
using WholeMart.InGame.Prop;
using WholeMart.InGame.Slot;
using R3;
using RabbitDog.Utility;
using WholeMart.InGame.State;
using Random = UnityEngine.Random;

namespace WholeMart.InGame
{
    public partial class InGameContext
    {
        private System.Threading.CancellationTokenSource snapshotSaveCts;
        private bool isRestoringSnapshot;
        public void SetIsRestoringSnapshot(bool value) => isRestoringSnapshot = value;
        private bool isSnapshotSaving = false;
        private void Awake()
        {
            EventPublisher = new InGameEventPublisher();
            Events = new InGameEvents(EventPublisher);
        }

        private void OnDestroy()
        {
            Reset(true);
            EventPublisher.Dispose();
            EventPublisher = null;
            Events = null;
        }

        public void Initialize(UI.InGameMain inGameMain, InGameEnterInfo enterInfo)
        {
            this.inGameMain = inGameMain;
            disposableBag = new DisposableBag();
            // BattleData = new StageBattleData(this);
            EnterInfo = enterInfo;

            globalRandom = new System.Random();
            allProps = new List<InGameNormalProp>();
            allSpecialProps = new List<PropBase>();
            missions = new InGameMission[EnterInfo.StageInfo.MissionIndexList.Length];
            for (var i = 0; i < missions.Length; i++)
            {
                var propData = EnterInfo.StageInfo.StagePropList[EnterInfo.StageInfo.MissionIndexList[i]];
                missions[i] = new InGameMission
                {
                    MissionIndex = i,
                    PropType = propData.propType,
                    MissionCount = propData.propCount,
                    CurrentCount = 0,
                };
            }
            limitTime = EnterInfo.StageInfo.TimeLimitSec;
            ticketGatheredCount = 0;

            var timeUntilHint = SpecOptionDict.HintTimeUntilHint;
            var hintDuration = SpecOptionDict.HintDuration;
            HintStatus = new HintStatus(timeUntilHint, hintDuration);
            HintStatus.OnHintStart += StartHint;
            HintStatus.OnHintEnd += EndHint;
            HintStatus.OnHintCancel += CancelHint;

            playTime = 0f;

            var allPropsCount = allProps.Count;
            var boundsSize = createArea.size;

            // prop 갯수에 따라 bounds의 높이와 오프셋을 조정한다.
            if (allPropsCount > 40)
            {
                boundsSize.y *= Mathf.Min(3, Mathf.Ceil(allPropsCount / 40f));
                createArea.size = boundsSize;
                createArea.center += new Vector3(0f, boundsSize.y / 2f, 0f);
            }

            foreach (var boosterNode in boosterNodes)
            {
                boosterNode.Initialize(this);
            }

            SlotController.Initialize(this);
            Events.OnBoosterUsed.Subscribe(this, (_, self) => self.HintStatus.CancelHint()).AddTo(ref disposableBag);
            Events.OnPropSlotted.Subscribe(this, (arg, self) => { if (arg.Item2) self.OnPropSlotted(arg.Item1); }).AddTo(ref disposableBag);
            // 슬롯 상태 변화 시 안정화 후 스냅샷 저장 요청
            // Events.OnPropSlotted.Subscribe(this, (_, self) => self.RequestSnapshotAfterStable()).AddTo(ref disposableBag);
        }

        public void Reset()
        {
            Reset(false);
        }

        private void Reset(bool isFromDestroy)
        {
            // BattleData = null;
            SlotController.Reset(isFromDestroy);
            disposableBag.Dispose();
            if (!isFromDestroy)
                tutorial.KillTutorial();
            EnterInfo = null;
            globalRandom = null;
            if (allProps != null)
            {
                // OnDestroy에서 호출되는 경우는 이미 모든 Prop이 파괴되었으므로 스킵
                if (!isFromDestroy)
                {
                    for (var i = 0; i < allProps.Count; i++)
                    {
                        Destroy(allProps[i].gameObject);
                    }
                }

                allProps?.Clear();
                allProps = null;
            }
            if (allSpecialProps != null)
            {
                // OnDestroy에서 호출되는 경우는 이미 모든 Prop이 파괴되었으므로 스킵
                if (!isFromDestroy)
                {
                    for (var i = 0; i < allSpecialProps.Count; i++)
                    {
                        Destroy(allSpecialProps[i].gameObject);
                    }
                }

                allSpecialProps?.Clear();
                allSpecialProps = null;
            }
            missions = null;
            RetryCount = 0;
            limitTime = 0f;
            ticketGatheredCount = 0;
            HintStatus = null;
            hintTargets = null;
            HintStatus.OnHintStart -= StartHint;
            HintStatus.OnHintEnd -= EndHint;
            HintStatus.OnHintCancel -= CancelHint;
            playTime = 0f;
            if (!isFromDestroy)
                inGameMain.Reset();
            snapshotSaveCts?.Cancel();
            snapshotSaveCts?.Dispose();
            snapshotSaveCts = null;
            
            if (!isFromDestroy)
            {
                for (var i = 0; i < boosterNodes.Length; i++)
                {
                    var boosterNode = boosterNodes[i];
                    boosterNode.Reset();
                }
            }
        }

        #region Snapshot
        MissionSnap[] cachedMissionsSnap;
        public InGameSnapshot CreateSnapshot()
        {
            if (cachedMissionsSnap == null)
            {
                cachedMissionsSnap = new MissionSnap[missions.Length];
            }
            
            for (var i = 0; i < missions.Length; i++)
            {
                cachedMissionsSnap[i] = new MissionSnap
                {
                    MissionIndex = missions[i].MissionIndex,
                    PropType = missions[i].PropType,
                    MissionCount = missions[i].MissionCount,
                    CurrentCount = missions[i].CurrentCount,
                };
            }
            
            var snapshot = new InGameSnapshot
            {
                stageId = CurrentLevel,
                version = Application.version,
                retryCount = RetryCount,
                limitTime = limitTime,
                playTime = playTime,
                ticketCount = ticketGatheredCount,
                isInfHeart = EnterInfo.IsInfHeart,
                challenge = new ChallengeSnap
                {
                    ChallengeId = EnterInfo.CurrentChallengeInfo.ChallengeId,
                    PropType = EnterInfo.CurrentChallengeInfo.PropType,
                    PropCount = EnterInfo.CurrentChallengeInfo.PropCount,
                },
                missions = cachedMissionsSnap
            };

            // props: all props 1:1 with type + slotIndex (use prop's own SlotIndex)
            if (allProps != null && allProps.Count > 0)
            {
                var arr = new PropSnap[allProps.Count];
                for (var i = 0; i < allProps.Count; i++)
                {
                    var p = allProps[i];
                    arr[i] = new PropSnap
                    {
                        type = p.PropType,
                        slotIndex = p.SlotIndex,
                        state = p.CurrentState
                    };
                }
                snapshot.props = arr;
            }
            else
            {
                snapshot.props = Array.Empty<PropSnap>();
            }

            // specials: type only, duplicates represent count
            if (allSpecialProps != null && allSpecialProps.Count > 0)
            {
                var types = new PropType[allSpecialProps.Count];
                for (var i = 0; i < allSpecialProps.Count; i++)
                {
                    types[i] = allSpecialProps[i]?.PropType ?? PropType.None;
                }
                snapshot.specials = types;
            }
            else
            {
                snapshot.specials = Array.Empty<PropType>();
            }

            return snapshot;
        }

        public bool TrySaveSnapshot()
        {
            // Save only from stage 20 and above
            if (!IsSnapshotSaveAllowed())
                return false;
            // If remaining time is 20s or less, delete snapshot and do not save
            if (ShouldDeleteSnapshotInstead())
            {
                InGameSnapshotStorage.Delete(CurrentLevel);
                return false;
            }
            if (EnterInfo?.StageInfo == null)
                return false;
            var snapshot = CreateSnapshot();
            return InGameSnapshotStorage.Save(snapshot);
        }

        public bool TrySaveSnapshotGuarded()
        {
            if (isSnapshotSaving)
                return false;
            if (!IsSnapshotSaveAllowed())
                return false;
            if (ShouldDeleteSnapshotInstead())
            {
                InGameSnapshotStorage.Delete(CurrentLevel);
                return false;
            }
            isSnapshotSaving = true;
            try
            {
                return TrySaveSnapshot();
            }
            finally
            {
                isSnapshotSaving = false;
            }
        }

        private List<(int slotIndex, InGameNormalProp prop)> GeneratePropsFromSnapshot(InGameSnapshot snapshot)
        {
            allProps = new List<InGameNormalProp>();

            var slotted = new List<(int slotIndex, InGameNormalProp prop)>();
            if (snapshot.props == null || snapshot.props.Length == 0)
                return slotted;

            for (int i = 0; i < snapshot.props.Length; i++)
            {
                var snap = snapshot.props[i];
                // Destroyed는 생성하지 않음
                if (snap.state == InGameNormalProp.State.Destroyed)
                    continue;

                GameObject prefab = PropLoader.Instance.GetPropPrefab(snap.type);
                var go = Instantiate(prefab, stageRoot);
                go.name = $"Prop_{snap.type}_{allProps.Count}";
                var prop = go.GetComponent<InGameNormalProp>();
                prop.SetContext(this);
                prop.SetIsMissionProp(missions);
                prop.transform.rotation = Random.rotationUniform;
                allProps.Add(prop);

                if (snap.state == InGameNormalProp.State.Slotted && snap.slotIndex >= 0)
                {
                    slotted.Add((snap.slotIndex, prop));
                }
            }

            // 배치: 공통 규칙만 사용 (스테이지 1 특별 규칙 제거)
            PlacePropsPoissonInBounds();

            return slotted;
        }

        public async Awaitable ApplySnapshot(InGameSnapshot snapshot)
        {
            isRestoringSnapshot = true;
            // 기본 진행 수치
            RetryCount = snapshot.retryCount;
            limitTime = snapshot.limitTime;
            playTime = snapshot.playTime;
            ticketGatheredCount = snapshot.ticketCount;
            EnterInfo.IsInfHeart = snapshot.isInfHeart;

            // 미션 카운트 복원 (구조 동일)
            if (snapshot.missions != null && missions != null && snapshot.missions.Length == missions.Length)
            {
                for (int i = 0; i < missions.Length; i++)
                {
                    missions[i].MissionIndex = snapshot.missions[i].MissionIndex;
                    missions[i].PropType = snapshot.missions[i].PropType;
                    missions[i].MissionCount = snapshot.missions[i].MissionCount;
                    missions[i].CurrentCount = snapshot.missions[i].CurrentCount;
                }
            }

            // 일반 프랍 상태 복원: 스냅샷 기반으로 생성하고, 슬로티드는 MoveToSlot 대상 수집
            var slotted = GeneratePropsFromSnapshot(snapshot);

            // 슬롯 순서대로 MoveToSlot 호출 (0부터)
            if (slotted.Count > 0)
            {
                slotted.Sort((a, b) => a.slotIndex.CompareTo(b.slotIndex));
                for (int i = 0; i < slotted.Count; i++)
                {
                    var (slotIndex, prop) = slotted[i];
                    while (!prop.IsLoadedMovementAssets)
                    {
                        // 대기
                        await Awaitable.NextFrameAsync();
                    }
                    prop.ForceClick();
                }
            }

            // 시간 경고는 복원 시 표시하지 않음
            InGameMain.TimeWarningEffect.SetActive(false);

            // 미션 카운트는 복원 값으로 덮어씀(슬롯 이동에 따른 카운트 변경 무시 목적)
            if (snapshot.missions != null && missions != null && snapshot.missions.Length == missions.Length)
            {
                for (int i = 0; i < missions.Length; i++)
                {
                    missions[i].CurrentCount = snapshot.missions[i].CurrentCount;
                }
            }

            // 특수 프랍 복원: 스냅샷 순서대로 하나씩 생성
            if (snapshot.specials != null && snapshot.specials.Length > 0)
            {
                for (int i = 0; i < snapshot.specials.Length; i++)
                {
                    var t = snapshot.specials[i];
                    if (t == PropType.None) continue;
                    GenerateSpecialProps(t, 1);
                }
            }
        }
        #endregion

        public void RequestSnapshotAfterStable(float initialDelay = 0.2f)
        {
            if (isRestoringSnapshot)
                return;

            if (!IsSnapshotSaveAllowed())
                return;
            if (ShouldDeleteSnapshotInstead())
            {
                InGameSnapshotStorage.Delete(CurrentLevel);
                return;
            }
            if (isSnapshotSaving)
                return;
            snapshotSaveCts?.Cancel();
            snapshotSaveCts?.Dispose();
            snapshotSaveCts = new System.Threading.CancellationTokenSource();
            var token = snapshotSaveCts.Token;
            RunSnapshotSaveAfterStable(initialDelay, token).Forget();
        }

        private bool IsSnapshotSaveAllowed()
        {
            return CurrentLevel >= 20;
        }

        private bool ShouldDeleteSnapshotInstead()
        {
            return limitTime <= 20f;
        }

        private async Awaitable RunSnapshotSaveAfterStable(float initialDelay, System.Threading.CancellationToken token)
        {
            try
            {
                // 약간 대기해 이동/머지 트리거 완료 대기
                await Awaitable.WaitForSecondsAsync(initialDelay, token);
                // 모든 프랍이 정지하고, 슬롯 프랍이 확정될 때까지 대기
                while (!token.IsCancellationRequested)
                {
                    if (IsSlotsStable())
                        break;
                    await Awaitable.NextFrameAsync(token);
                }

                if (!token.IsCancellationRequested)
                {
                    TrySaveSnapshotGuarded();
                }
            }
            catch { /* ignore */ }
        }

        private bool IsSlotsStable()
        {
            if (allProps == null)
                return false;

            // 어떤 프랍도 이동 중이 아니어야 함
            for (int i = 0; i < allProps.Count; i++)
            {
                var p = allProps[i];
                if (p == null)
                    continue;
                if (p.CurrentState == InGameNormalProp.State.Moving)
                    return false;
                if (p.IsSlotted && p.SlotIndex < 0)
                    return false;
            }

            return true;
        }

        public async Awaitable WaitUntilSlotsStable(float initialDelay = 0f, float maxWaitSeconds = 5f)
        {
            if (initialDelay > 0f)
            {
                await Awaitable.WaitForSecondsAsync(initialDelay);
            }

            float waited = 0f;
            while (waited < maxWaitSeconds)
            {
                if (IsSlotsStable())
                    break;
                await Awaitable.NextFrameAsync();
                waited += Time.deltaTime;
            }
        }

        #region Prop
        public void GenerateProps()
        {
            // Basic validation
            if (EnterInfo == null || EnterInfo.StageInfo == null)
            {
                Debug.LogWarning("[InGameContext] EnterInfo/StageInfo is null. GenerateProps aborted.");
                return;
            }

            // Build all props (instantiate + initialize)
            CreatePropsFromStageInfo();

            // Placement per stage
            if (CurrentLevel == 1)
            {
                PlacePropsStage1();
            }
            else
            {
                PlacePropsPoissonInBounds();
            }
        }

        public void GenerateSpecialProps(PropType propType, int count)
        {
            createArea.enabled = true;
            GameObject go = PropLoader.Instance.GetPropPrefab(propType);
            var maxPosYForAllProps = allProps
                .Select(x => x.transform.position.y)
                .DefaultIfEmpty(0f)
                .Max();
            for (var i = 0; i < count; i++)
            {
                GameObject gameObj = Instantiate(go, stageRoot);
                gameObj.name = ZString.Format("Special_{0}_{1}", propType, i);
                var prop = gameObj.GetComponent<PropBase>();
                prop.SetContext(this);
                var bounds = createArea.bounds;
                var randomPoint = new Vector3(
                    globalRandom.Next(bounds.min.x, bounds.max.x),
                    maxPosYForAllProps + 1f,
                    globalRandom.Next(bounds.min.z, bounds.max.z)
                );
                prop.transform.position = randomPoint;
                prop.transform.rotation = Random.rotationUniform;
                allSpecialProps.Add(prop);
            }
            createArea.enabled = false;
        }

        public List<InGameNormalProp> GetAbleToTargetProps(int groupCount)
        {
            // 파괴되지 않은 모든 Prop을 복사 후 셔플
            using var _ = ListPool<InGameNormalProp>.Get(out var copiedAllProps);
            copiedAllProps.AddRange(allProps);
            copiedAllProps.RemoveAll(x => x.IsDestroyed);
            globalRandom.Shuffle(copiedAllProps);

            // 그룹화 및 정렬
            // 1. PropType별로 그룹화
            // 2. 필드에 있는 프랍들을 우선하기 위해 IsInField에 따라 정렬
            // 3. 3개씩 묶어서 리스트로 변환
            var groupedAndSorted = copiedAllProps
                .GroupBy(i => i.PropType)
                .SelectMany(group =>
                    group
                        .OrderBy(x => x.IsInField)
                        .Select((item, index) => ( item, index ))
                        .GroupBy(x => x.index / 3)
                        .Select(g => g.Select(x => x.item).ToListFromPool())
                )
                .ToListFromPool();

            // 혹시 몰라서 빈 그룹이 있을 수 있으니 제거
            groupedAndSorted.RemoveAll(x => x.Count == 0);

            globalRandom.Shuffle(groupedAndSorted);

            // 1. 미션인 Prop이 뒤로 가도록
            // 2. 3개중 필드에 많이 있는 Prop이 우선
            groupedAndSorted.Sort((a, b) =>
            {
                if (a[0].IsMissionProp != b[0].IsMissionProp)
                {
                    return a[0].IsMissionProp ? 1 : -1;
                }

                return b.Count(y => y.IsInField).CompareTo(a.Count(x => x.IsInField));
            });

            // 앞에서부터 groupCount 만큼 그룹을 가져옴
            var res = new List<InGameNormalProp>();
            for (var i = 0; i < groupedAndSorted.Count; i++)
            {
                if (groupCount == 0)
                    break;

                var list = groupedAndSorted[i];
                res.AddRange(list);
                groupCount--;
            }

            foreach (var list in groupedAndSorted)
            {
                ListPool<InGameNormalProp>.Release(list);
            }

            ListPool<List<InGameNormalProp>>.Release(groupedAndSorted);
            return res;
        }

        public bool GetMissionProps(List<InGameNormalProp> ret)
        {
            ret.Clear();
            
            var hasIncompleteMission = false;
            foreach (var m in missions)
            {
                if (!m.IsComplete)
                {
                    hasIncompleteMission = true;
                    break;
                }
            }

            if (!hasIncompleteMission)
                return false;
            
            var index = 0;
            while (true)
            {
                index = globalRandom.Next(missions.Length);
                if (!missions[index].IsComplete)
                {
                    break;
                }
            }

            InGameMission mission = missions[index];
            PropType propType = mission.PropType;
            using var _1 = ListPool<InGameNormalProp>.Get(out List<InGameNormalProp> inFieldProps);
            using var _2 = ListPool<InGameNormalProp>.Get(out List<InGameNormalProp> slottedProps);

            foreach (InGameNormalProp prop in allProps)
            {
                if (prop.PropType != propType)
                    continue;

                if (prop.IsDestroyed)
                    continue;

                if (prop.IsInField)
                {
                    inFieldProps.Add(prop);
                }
                else
                {
                    slottedProps.Add(prop);
                }
            }

            if (inFieldProps.Count == 0)
            {
                return false;
            }

            globalRandom.Shuffle(inFieldProps);
            globalRandom.Shuffle(slottedProps);
            var count = 0;

            for (var i = 0; i < inFieldProps.Count; i++)
            {
                InGameNormalProp prop = inFieldProps[i];
                ret.Add(prop);
                if (++count == 3)
                {
                    break;
                }
            }

            if (count < 3)
            {
                for (var i = 0; i < slottedProps.Count; i++)
                {
                    InGameNormalProp prop = slottedProps[i];
                    ret.Add(prop);
                    if (++count == 3)
                    {
                        break;
                    }
                }
            }

            return true;
        }

        private void OnPropSlotted(PropBase prop)
        {
            if (isRestoringSnapshot)
                return;
            DecreaseMissionCount(prop.PropType, 1);
        }

        public void IncreaseMissionCount(PropType propType, int count)
        {
            foreach (var mission in missions)
            {
                if (mission.PropType != propType)
                    continue;

                mission.CurrentCount -= count;
                EventPublisher.MissionChangedSubject.OnNext((mission, count));
                return;
            }
        }

        public void DecreaseMissionCount(PropType propType, int count)
        {
            foreach (var mission in missions)
            {
                if (mission.PropType != propType)
                    continue;

                mission.CurrentCount += count;
                EventPublisher.MissionChangedSubject.OnNext((mission, -count));
                return;
            }
        }

        public void AddTicketGatheredCount(int count = 1)
        {
            ticketGatheredCount += count;
            EventPublisher.TicketGatheredSubject.OnNext(ticketGatheredCount);
        }
        #endregion

        #region Time
        public void AddPlayTime(float deltaTime)
        {
            playTime += deltaTime;
        }

        public void DecreaseLimitTime(float amount)
        {
            if (freezeTimer)
                return;

            limitTime -= amount;
            if (limitTime < 0)
            {
                limitTime = 0;
            }

            InGameMain.TimeWarningEffect.SetActive(limitTime < 10f);
        }

        public void AddLimitTime(float amount)
        {
            limitTime += amount;
        }

        public void StartFreezeTimer()
        {
            freezeTimer = true;
            InGameMain.HudItemFreezingBeam.gameObject.SetActive(true);
        }

        public void StopFreezeTimer()
        {
            freezeTimer = false;
            InGameMain.HudItemFreezingBeam.gameObject.SetActive(false);
        }
        #endregion

        #region Hint
        private List<InGameNormalProp> hintTargets;
        private bool StartHint()
        {
            hintTargets = SlotController.GetHintableProps();

            if (hintTargets == null)
                return false;

            if (hintTargets.Count == 0)
            {
                hintTargets = null;
                return false;
            }

            foreach (var prop in hintTargets)
            {
                prop.FadeInOutline(0.25f);
            }
            return true;
        }

        private void EndHint()
        {
            CancelHint();
        }

        private void CancelHint()
        {
            if (hintTargets == null)
                return;

            foreach (var prop in hintTargets)
            {
                prop.FadeOutOutline(0.25f);
            }
            hintTargets = null;
        }

        public bool FindRandomTargetsInField(PropType propType, int count, List<InGameNormalProp> resultProps)
        {
            using var _ = ListPool<InGameNormalProp>.Get(out var inFieldProps);
            foreach (var prop in allProps)
            {
                if (prop.PropType == propType && prop.IsInField && !prop.IsDestroyed)
                {
                    inFieldProps.Add(prop);
                }
            }

            if (inFieldProps.Count < count)
            {
                return false;
            }

            globalRandom.Shuffle(inFieldProps);
            for (var i = 0; i < count; i++)
            {
                resultProps.Add(inFieldProps[i]);
            }
            return true;
        }
        #endregion

        public int GetCurrentStarCount()
        {
            if (EnterInfo == null || EnterInfo.StageInfo == null)
                return 0;

            return EnterInfo.StageInfo.GetStarCountByLimitTime(limitTime);
        }
        
        public void IncreaseItemUseCount(AssetType type)
        {
            itemUseCountDict[type]++;
        }
        
        public int GetTotalItemUseCount()
        {
            return itemUseCountDict.Values.Sum();
        }
    }
}
