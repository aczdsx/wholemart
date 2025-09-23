using System;
using System.Collections.Generic;
using System.Linq;
using Com.Cookapps.AppLovin;
using TMPro;
using UnityEngine;
using RabbitDog;
using WholeMart.Common;

public enum AdNetworkState
{
    None,
    Closed,
    Failed,
    Rewarded
}

public class AdNetworkManager : SingletonMonoBehaviour<AdNetworkManager>
{
    #region field - serialized

    #endregion


    #region field - normal

    public static bool requestLock = false;

    private static string lastWhere;
    private static AdNetworkAppLovin adNetwork = null;

    private Action<bool> eventAdClose;
    private bool isInitialized = false;
    private float adCheckTime = 0f;

    #endregion


    #region public

    /// <summary>
    /// 광고 네트워크 초기화를 구글 가족 정책 시스템이 완료된 후 처리하도록 함
    /// </summary>
    public void AdNetworkInit()
    {
#if UNITY_EDITOR
        return;
#endif

        if (isInitialized)
        {
            Debug.Log("[MAX_TEST] : AdNetworkManager::AdNetworkInit -> isInitialized!");
            return;
        }

        Debug.Log("[MAX_TEST] : AdNetworkManager::AdNetworkInit");

        if (adNetwork == null)
        {
            adNetwork = new AdNetworkAppLovin();
            // adNetwork.Init();
        }

        isInitialized = true;
    }

    /// <summary>
    /// 리워드 광고 송출
    /// </summary>
    public void ShowRewardAd(string at, Action<bool> closeHandler = null)
    {
#if UNITY_EDITOR
        // PopupManager.Inst.ShowToast("리워드 광고 시청 완료");
        // PDManager.Data.Info.AddAdWatchCount();
        // LogManager.AD_START("RewardedAd", at);
        closeHandler?.Invoke(true);
        OnAdReward();
        return;
#endif

        if (requestLock)
        {
            // PopupManager.Inst.ShowToast("AD_Toast_Wait_And_Do_After".Localize());
            // LogManager.AD_FAIL("RewardedAd", at);
            return;
        }

        requestLock = true;

        // if (adNetwork.IsRewardedVideoReady())
        // {
        //     PDManager.Data.Info.AddAdWatchCount();
        //     LogManager.AD_START("RewardedAd", at);
        //     requestLock = false;
        //     adNetwork.ShowRewardedVideo();
        //     LogManager.Instance.AD_START(at);
        // }
        // else
        // {
        //     PopupManager.Inst.ShowToast("AD_Toast_Wait_And_Do_After".Localize());
        //     adNetwork.RequestRewardedVideo();
        //     requestLock = false;
        //     LogManager.AD_FAIL("RewardedAd", at);
        // }

        eventAdClose = closeHandler;
    }

    /// <summary>
    /// 인터스티셜 광고 송출
    /// </summary>
    public void ShowInterstitialAd(string at)
    {
        //광고제거
        // if (PDManager.Data.Info.IsAdRemoved)
        // {
        //     OnAdClosed();
        //     return;
        // }

#if UNITY_EDITOR
        // PopupManager.Inst.ShowToast("인터스티셜 시청 완료");
        // PDManager.Data.Info.AddAdWatchCount();
        // LogManager.AD_START("InterstitialAd", at);
        OnAdClosed();
        return;
#endif

        if (requestLock)
        {
            // LogManager.AD_FAIL("InterstitialAd", at);
            return;
        }

        requestLock = true;

        // if (adNetwork.IsInterstitialVideoReady())
        // {
        //     PDManager.Data.Info.AddAdWatchCount();
        //     LogManager.AD_START("InterstitialAd", at);
        //
        //     requestLock = false;
        //     adNetwork.ShowInterstitialVideo();
        //     LogManager.Instance.AD_START(at);
        // }
        // else
        // {
        //     adNetwork.RequestInterstitialVideo();
        //     requestLock = false;
        //     LogManager.AD_FAIL("InterstitialAd", at);
        // }

        eventAdClose = null;
    }

    /// <summary>
    /// AB테스트 그룹 조회
    /// </summary>
    /// <returns></returns>

    public bool IsShowableAdFreeButton()
    {
        int unlockStage = 0;
        // if (GetABGroup() == 1)
        //     return false;

        // unlockStage = (int)SpecOptionDict.LOCK_AD_REMOVE(eOption.LOCK_AD_REMOVE);
        // return Facade.stage >= unlockStage;
        return false;
    }

    /// <summary>
    /// 광고 팝업 해제 여부
    /// </summary>
    public bool IsUnlockAdRemove()
    {
        return false; //Facade.stage >= (int) SpecCall.Option(eOption.AD_REMOVE_UNLOCK_STAGE);
    }

    /// <summary>
    /// 광고 구매유도팝업 해제 여부
    /// </summary>
    public bool IsUnlockAdChoice()
    {
        return false; // Facade.stage >= (int) SpecCall.Option(eOption.AD_CHOICE_UNLOCK_STAGE);
    }

    /// <summary>
    /// 인터스티셜 체크
    /// </summary>
    /// <returns></returns>
    public bool IsUnlockInterstitialAd(bool isPrev = false)
    {
        int unlockStage = 0;

#if WHOLE_MART
        // if (GetABGroup() == 1)
        //     return false;

        unlockStage = (int)SpecCall.Option(eOption.AD_UNLOCK_STAGE_B);
        return Facade.stage >= unlockStage - (isPrev ? 1 : 0);
#endif

        // if (GetABTestGroup() == ABTestGroup.A)
        {
            //홀수 유저(그룹 A)
            // unlockStage = (int) SpecCall.Option(eOption.AD_UNLOCK_STAGE_A);
        }
        // else
        {
            //짝수 유저(그룹 B)
            // unlockStage = (int) SpecCall.Option(eOption.AD_UNLOCK_STAGE_B);
        }

        // return Facade.stage >= unlockStage;
        return false;
    }

    public void TryShowInterstitialAd(string at)
    {
        if (!IsUnlockInterstitialAd())
        {
            return;
        }

        // if (!PDManager.Data.Info.IsAdRemoved && !PDManager.Data.Info.IsShowAdChoice)
        // {
        //     return;
        // }

        if (Time.realtimeSinceStartup < adCheckTime)
        {
            return;
        }

        // var lastTime = PDManager.Data.Info.LastAdTimeSec.Value;
        // var stagePlayCount = PDManager.Data.Info.AdStagePlayCount.Value;
        // bool needWatchAd = lastTime == 0;
#if WHOLE_MART
        if (PDManager.Data.Shop.PayCount > 0)
        {
            needWatchAd |= stagePlayCount >= (int) SpecCall.Option(eOption.AD_CONDITION_PLAY_COUNT_PU) && TimeSystem.Inst.CurrentUnixTimestamp > lastTime + SpecCall.Option(eOption.AD_CONDITION_PLAY_SEC_PU);
        }
        else
        {
            needWatchAd |= stagePlayCount >= (int) SpecCall.Option(eOption.AD_CONDITION_PLAY_COUNT) && TimeSystem.Inst.CurrentUnixTimestamp > lastTime + SpecCall.Option(eOption.AD_CONDITION_PLAY_SEC);
        }
#else
        // needWatchAd |= stagePlayCount >= (int) SpecCall.Option(eOption.AD_CONDITION_PLAY_COUNT) && TimeSystem.Inst.CurrentUnixTimestamp > lastTime + SpecCall.Option(eOption.AD_CONDITION_PLAY_SEC);
#endif

        // if (needWatchAd)
        {
            ShowInterstitialAd(at);
        }
    }

    /// <summary>
    /// 결과 처리
    /// </summary>
    /// <param name="result"></param>
    public void HandleShowResult(AdNetworkState result)
    {
        switch (result)
        {
            case AdNetworkState.Rewarded:
                OnAdReward();
                eventAdClose?.Invoke(true);
                break;

            case AdNetworkState.Closed:
                Debug.Log("HandleOnAdClosed event received.");
                OnAdClosed();
                break;

            case AdNetworkState.Failed:
                // PopupManager.Inst.ShowToast("AD_Toast_Wait_And_Do_After".Localize());
                Debug.Log("The ad failed to be shown.");
                break;
        }
    }

    public void OnAdReward()
    {
        adCheckTime = Time.realtimeSinceStartup + 60f;
    }

    public void OnAdClosed()
    {
        // PDManager.Data.Info.ResetAdData();
        // PDManager.SaveImmediately();
    }

    #endregion


    #region protected

    #endregion


    #region private

    #endregion


    #region lifecycle

    private void Update()
    {
        if (!isInitialized)
        {
            return;
        }

        if (adNetwork != null)
        {
            // HandleShowResult(adNetwork.UpdateCheckState());
        }
    }

    #endregion
}
