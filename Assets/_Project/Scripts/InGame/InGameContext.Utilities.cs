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
        private const float radiusPadding = 0.1f;   // 반경 여유(충돌 방지용)
        private const int maxAttemptsPerProp = 100; // 각 prop당 최대 시도

        private void CreatePropsFromStageInfo()
        {
            var stageInfo = EnterInfo.StageInfo;
            for (var i = 0; i < stageInfo.StagePropList.Count; i++)
            {
                var stageProp = stageInfo.StagePropList[i];
                GameObject prefab = PropLoader.Instance.GetPropPrefab(stageProp.propType);
                for (var j = 0; j < stageProp.propCount; j++)
                {
                    GameObject instance = Instantiate(prefab, stageRoot);
                    instance.name = $"Prop_{stageProp.propType}_{j}";
                    var prop = instance.GetComponent<InGameNormalProp>();
                    prop.SetContext(this);
                    prop.SetIsMissionProp(missions);
                    prop.transform.rotation = Random.rotationUniform;
                    allProps.Add(prop);
                }
            }
        }

        private void PlacePropsStage1()
        {
            createArea.enabled = false;
            Vector3[] fixedPositions = GenerateGridPositions(
                rows: 3,
                columns: 3,
                spacing: 3.5f,
                randomRange: 0.5f,
                startPosition: createArea.center
            );
            int posIndex = 0;
            for (int i = 0; i < allProps.Count; i++)
            {
                if (posIndex >= fixedPositions.Length) posIndex = 0;
                allProps[i].transform.position = fixedPositions[posIndex++];
            }
        }

        private void PlacePropsRandomInBounds()
        {
            createArea.enabled = true;

            var bounds = createArea.bounds;
            for (int i = 0; i < allProps.Count; i++)
            {
                var randomPoint = new Vector3(
                    globalRandom.Next(bounds.min.x, bounds.max.x),
                    globalRandom.Next(bounds.min.y, bounds.max.y),
                    globalRandom.Next(bounds.min.z, bounds.max.z)
                );
                allProps[i].transform.position = randomPoint;
            }

            createArea.enabled = false;
        }

        private static Vector3[] GenerateGridPositions(int rows, int columns, float spacing, float randomRange, Vector3 startPosition)
        {
            Vector3[] positions = new Vector3[rows * columns];

            // 그리드의 전체 너비와 높이 계산
            float totalWidth = (columns - 1) * spacing;
            float totalHeight = (rows - 1) * spacing;

            // 시작 위치 계산 (그리드의 중앙이 startPosition이 되도록)
            Vector3 gridStart = startPosition - new Vector3(totalWidth / 2f, 0, totalHeight / 2f);

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    int index = row * columns + col;

                    var randomOffset = Random.insideUnitCircle;
                    randomOffset *= randomRange;
                    positions[index] = gridStart +
                                       new Vector3(col * spacing, 0, row * spacing) +
                                       new Vector3(randomOffset.x, 0, randomOffset.y);
                }
            }

            return positions;
        }

        // 공간 해시(셀) = r_max / sqrt(3)
        private void PlacePropsPoissonInBounds()
        {
            createArea.enabled = true;
            var bounds = createArea.bounds;

            // 반경을 미리 추정하고, 최대 반경으로 셀 크기 결정
            var radii = new float[allProps.Count];
            float maxR = 0f;
            for (int i = 0; i < allProps.Count; i++)
            {
                radii[i] = EstimateRadius(allProps[i]) + radiusPadding;
                if (radii[i] > maxR) maxR = radii[i];
            }
            float cell = maxR / Mathf.Sqrt(3f);

            // 공간 해시: 셀 좌표 -> 인덱스 목록
            var grid = new Dictionary<Vector3Int, List<int>>(capacity: allProps.Count * 2);
            var positions = new Vector3[allProps.Count];

            for (int i = 0; i < allProps.Count; i++)
            {
                bool placed = false;

                for (int attempt = 0; attempt < maxAttemptsPerProp; attempt++)
                {
                    // 박스 볼륨 내 균일 샘플
                    var p = new Vector3(
                        globalRandom.Next(bounds.min.x, bounds.max.x),
                        globalRandom.Next(bounds.min.y, bounds.max.y),
                        globalRandom.Next(bounds.min.z, bounds.max.z)
                    );

                    if (IsFreeSpatial(p, i, radii, positions, grid, cell))
                    {
                        positions[i] = p;
                        RegisterSpatial(i, p, grid, cell);
                        placed = true;
                        break;
                    }
                }

                // 실패 시 마지막에 한 번 더 완화된 시도(마진 제거)
                if (!placed)
                {
                    float rBackup = radii[i];
                    radii[i] = Mathf.Max(0f, rBackup - radiusPadding); // 살짝 완화
                    for (int attempt = 0; attempt < maxAttemptsPerProp; attempt++)
                    {
                        var p = new Vector3(
                            globalRandom.Next(bounds.min.x, bounds.max.x),
                            globalRandom.Next(bounds.min.y, bounds.max.y),
                            globalRandom.Next(bounds.min.z, bounds.max.z)
                        );
                        if (IsFreeSpatial(p, i, radii, positions, grid, cell))
                        {
                            positions[i] = p;
                            RegisterSpatial(i, p, grid, cell);
                            placed = true;
                            break;
                        }
                    }
                    radii[i] = rBackup; // 원복(데이터 일관성)
                }

                // 그래도 실패하면 랜덤 배치(최후 수단)
                if (!placed)
                {
                    positions[i] = new Vector3(
                        globalRandom.Next(bounds.min.x, bounds.max.x),
                        globalRandom.Next(bounds.min.y, bounds.max.y),
                        globalRandom.Next(bounds.min.z, bounds.max.z)
                    );
                }
            }

            for (int i = 0; i < allProps.Count; i++)
            {
                var p = positions[i];
                p.y = p.y + 0.5f; // 약간 위로 올려서 살짝 띄움
                allProps[i].transform.position = p;
            }

            createArea.enabled = false;
        }

        private bool IsFreeSpatial(
            Vector3 p, int idx,
            float[] radii, Vector3[] positions,
            Dictionary<Vector3Int, List<int>> grid,
            float cell)
        {
            var key = Hash(p, cell);
            // 반경 가변이므로 이웃 탐색 범위를 보수적으로 설정
            int range = Mathf.CeilToInt((radii[idx] + GetMaxNeighborRadius(radii)) / cell);

            for (int dz = -range; dz <= range; dz++)
            for (int dy = -range; dy <= range; dy++)
            for (int dx = -range; dx <= range; dx++)
            {
                var k = new Vector3Int(key.x + dx, key.y + dy, key.z + dz);
                if (!grid.TryGetValue(k, out var list)) continue;

                for (int i = 0; i < list.Count; i++)
                {
                    int j = list[i];
                    float minDist = radii[idx] + radii[j];
                    if ((p - positions[j]).sqrMagnitude < (minDist * minDist))
                        return false;
                }
            }
            return true;
        }

        private void RegisterSpatial(int idx, Vector3 p,
            Dictionary<Vector3Int, List<int>> grid, float cell)
        {
            var key = Hash(p, cell);
            if (!grid.TryGetValue(key, out var list))
            {
                list = new List<int>(4);
                grid[key] = list;
            }
            list.Add(idx);
        }

        private Vector3Int Hash(Vector3 p, float cell)
        {
            return new Vector3Int(
                Mathf.FloorToInt(p.x / cell),
                Mathf.FloorToInt(p.y / cell),
                Mathf.FloorToInt(p.z / cell)
            );
        }

        private float GetMaxNeighborRadius(float[] radii)
        {
            // 최대값은 미리 구해도 되지만, 간결하게 재사용
            float m = 0f;
            for (int i = 0; i < radii.Length; i++) if (radii[i] > m) m = radii[i];
            return m;
        }

        // 콜라이더/렌더러에서 반경 추정(없으면 기본값)
        private float EstimateRadius(InGameNormalProp prop)
        {
            float r = 0.5f; // 기본값

            var col = prop.GetComponentInChildren<Collider>();
            if (col != null)
            {
                // SphereCollider면 정확히, 아니면 AABB 대각선 절반
                if (col is SphereCollider sc)
                {
                    // 로컬 스케일 고려(대략적인 최대축 스케일)
                    float s = prop.transform.lossyScale.x;
                    s = Mathf.Max(s, Mathf.Max(prop.transform.lossyScale.y, prop.transform.lossyScale.z));
                    r = Mathf.Max(r, sc.radius * s);
                }
                else
                {
                    var ext = col.bounds.extents;
                    r = Mathf.Max(r, ext.magnitude * 0.7f); // 보수적 축소 계수
                }
            }
            else
            {
                var rend = prop.GetComponentInChildren<Renderer>();
                if (rend != null)
                {
                    var ext = rend.bounds.extents;
                    r = Mathf.Max(r, ext.magnitude * 0.6f);
                }
            }
            return r;
        }

        public void SendAppEventStageStart()
        {
            var difficulty = AppEventHelper.GetDifficultyAppEventString(EnterInfo.StageInfo.Difficulty);
            var booster1State = 0;
            var booster2State = 0;
            EnterInfo.Boosters?.TryGetValue(AssetType.PreBooster1, out booster1State);
            EnterInfo.Boosters?.TryGetValue(AssetType.PreBooster2, out booster2State);
            var totalBoosterCount = EnterInfo.Boosters?.Count ?? 0;
            var stageData = UserDataManager.Instance.GetStageData();
            var basicData = UserDataManager.Instance.GetBasicData();
            var totalTryCount = 1 + stageData.FailStackCount;
            var tryCountInSession = 1 + stageData.FailStackCountThisSession;
            var streakBonus = basicData.WinStreak;
            var streakBonusGrade = Math.Clamp(streakBonus, 0, SpecDataManager.Instance.SpecStreak.All.Max(x => x.streak_step));
            var userCoinBalance = UserDataManager.Instance.GetAssetData().GetAssetAmount(AssetType.Coin);
            
            LogManager.STAGE_START(difficulty, totalBoosterCount, 0, booster1State, booster2State, totalTryCount, tryCountInSession, streakBonus, streakBonusGrade, userCoinBalance, string.Empty, string.Empty);
        }

        public void SendAppEventStageEnd(InGameFailType failType)
        {
            var stageData = UserDataManager.Instance.GetStageData();
            var basicData = UserDataManager.Instance.GetBasicData();
            var result = failType switch
            {
                InGameFailType.UserQuit => "quit",
                InGameFailType.None => "clear",
                _ => "fail"
            };
            var resultGrade = failType == InGameFailType.None ? GetCurrentStarCount() : 0;
            var failTypeString = AppEventHelper.GetFailTypeAppEventString(failType);
            var totalTryCount = 1 + stageData.FailStackCount;
            var tryCountInSession = 1 + stageData.FailStackCountThisSession;
            var playTimeInSeconds = (int)playTime;
            var streakBonus = basicData.WinStreak;
            var streakBonusGrade = Math.Clamp(streakBonus, 0, SpecDataManager.Instance.SpecStreak.All.Max(x => x.streak_step));
            var feverActivated = 0;//BattleSpecialAbilityManager.Inst.FeverCount;
            var feverTime = 0;//(int) BattleSpecialAbilityManager.Inst.FeverTime;
            var feverBomb = 0;//BattleSpecialAbilityManager.Inst.FeverEatBombCount;
            var itemSpeedUpUsed = itemUseCountDict[AssetType.InGameItem1];
            var itemMagnifierUsed  = itemUseCountDict[AssetType.InGameItem2];
            var itemShrinkUsed  = itemUseCountDict[AssetType.InGameItem3];
            var itemStopWatchUsed  = itemUseCountDict[AssetType.InGameItem4];
            var totalItemUsed = GetTotalItemUseCount();
            var continueCount = RetryCount;
            var movesLeft = (int) limitTime;
            var goalsLeftTypeCount = Missions.Count(x => !x.IsComplete);
            var goalsLeft = Missions.Sum(x => x.MissionCount - x.CurrentCount);
            var eventGoodsEarned = new List<string>();
            // var boosterGoodsEarned = new List<string>();ss
            var coinEarned = 0;
            var userCoinBalance = UserDataManager.Instance.GetAssetData().GetAssetAmount(AssetType.Coin);
            
            
            if (ticketGatheredCount > 0) eventGoodsEarned.Add($"ticket {ticketGatheredCount}");
            // if (BonusGold > 0) eventGoodsEarned.Add($"coin {BonusGold}");
            // if (AnimalEatenCount > 0) eventGoodsEarned.Add($"animal {AnimalEatenCount}");
            
            // var dic = BattleSpecialAbilityManager.Inst.DicSpecialPropEatenCount;
            // if (dic[eSpecialProp.Special_Clock] > 0) boosterGoodsEarned.Add($"clock {dic[eSpecialProp.Special_Clock]}");
            // if (dic[eSpecialProp.Special_Lightning] > 0) boosterGoodsEarned.Add($"lightning {dic[eSpecialProp.Special_Lightning]}");
            // if (dic[eSpecialProp.Special_Fever] > 0) boosterGoodsEarned.Add($"fever {dic[eSpecialProp.Special_Fever]}");
            //
            var eventGoodsEarnedString = string.Join(",", eventGoodsEarned);
            var boosterGoodsEarnedString = string.Empty;//string.Join(",", boosterGoodsEarned);
            //
            LogManager.STAGE_END(result, resultGrade, failTypeString, totalTryCount,
             tryCountInSession, playTimeInSeconds, streakBonus, streakBonusGrade,
              feverActivated, feverTime, feverBomb, itemSpeedUpUsed,
              itemMagnifierUsed, itemShrinkUsed, itemStopWatchUsed, totalItemUsed,
              continueCount, movesLeft, goalsLeftTypeCount, goalsLeft, eventGoodsEarnedString,
              boosterGoodsEarnedString, coinEarned, userCoinBalance);
        }

        internal void SendAppEventContinue(InGameFailType failType, int continueCost)
        {
            var stageData = UserDataManager.Instance.GetStageData();
            var difficulty = AppEventHelper.GetDifficultyAppEventString(EnterInfo.StageInfo.Difficulty);
            var failTypeString = AppEventHelper.GetFailTypeAppEventString(failType);
            var continueInRow = RetryCount;
            var cost = continueCost;
            var totalTryCount = 1 + stageData.FailStackCount;
            var tryCountInSession = 1 + stageData.FailStackCountThisSession;
            var userCoinBalance = UserDataManager.Instance.GetAssetData().GetAssetAmount(AssetType.Coin);
            
            LogManager.STAGE_CONTINUE(difficulty, failTypeString, continueInRow, cost, totalTryCount, tryCountInSession, userCoinBalance);
        }
    }
}
