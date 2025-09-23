using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Cysharp.Threading.Tasks;


namespace Com.Cookapps.AppLovin
{
    public class AdNetworkAppLovin
    {
//         #region field - serialized
//
//         #endregion
//
//
//         #region field - normal
//
//         private bool IsSdkInitialized { get; set; }
//         private bool created = false;
//         private bool readyRewardedVideoClosed = false;
//         private bool readyRewardedVideoReward = false;
//         private bool readyInterstitalClosed = false;
//
// #if UNITY_IOS
//         private string MaxSdkKey = "GieITmgGZW1s4hAO95Vi_ng7mPDu0FRHz4ZVqFnNnoEsTPEcUlKUV0cGQq8Q4ai1fHXTWIsI458TUMA-5UTbU4";
//         private string InterstitialAdUnitId = "b69773d697687cef";
//         private string RewardedAdUnitId = "ca34e58905b5617b";
// #else
//         private string MaxSdkKey = "GieITmgGZW1s4hAO95Vi_ng7mPDu0FRHz4ZVqFnNnoEsTPEcUlKUV0cGQq8Q4ai1fHXTWIsI458TUMA-5UTbU4";
//         private string InterstitialAdUnitId = "5a9f4e24473b3c5c";
//         private string RewardedAdUnitId = "1bd1201857623b31";
// #endif
//
//         private int _rewardedRetryAttempt;
//         private int RewardedRetryAttempt
//         {
//             get => this._rewardedRetryAttempt;
//             set
//             {
//                 if (value > 7)
//                 {
//                     this._rewardedRetryAttempt = 1;
//                 }
//                 else
//                 {
//                     this._rewardedRetryAttempt = value;
//                 }
//             }
//         }
//
//         private int _interstitialRetryAttempt;
//         private int InterstitialRetryAttempt
//         {
//             get => this._interstitialRetryAttempt;
//             set
//             {
//                 if (value > 7)
//                 {
//                     this._interstitialRetryAttempt = 1;
//                 }
//                 else
//                 {
//                     this._interstitialRetryAttempt = value;
//                 }
//             }
//         }
//
//         #endregion
//
//
//         #region public
//
//         public void Init()
//         {
//             pxp.LogColor("[MAX_TEST] : AdNetworkAppLovin::Init", Color.green);
//
//             MaxSdkCallbacks.OnSdkInitializedEvent += this.OnSdkInitialized;
//
//             MaxSdk.InvokeEventsOnUnityMainThread = false;
//             MaxSdk.SetSdkKey(this.MaxSdkKey);
//             MaxSdk.InitializeSdk();
//         }
//
//         /// <summary>
//         /// 광고 요청
//         /// </summary>
//         public void RequestRewardedVideo()
//         {
//             pxp.LogColor("[MAX_TEST] : AdNetworkAppLovin::RequestRewardedVideo", Color.green);
//             // rewardedStatusText.text = "Loading...";
//             MaxSdk.LoadRewardedAd(this.RewardedAdUnitId);
//         }
//
//         public void RequestInterstitialVideo()
//         {
//             pxp.LogColor("[MAX_TEST] : AdNetworkAppLovin::RequestInterstitial", Color.green);
//             MaxSdk.LoadInterstitial(this.InterstitialAdUnitId);
//
//         }
//
//         /// <summary>
//         /// 광고 시청
//         /// </summary>
//         public void ShowRewardedVideo()
//         {
//             if (MaxSdk.IsRewardedAdReady(this.RewardedAdUnitId))
//             {
//                 pxp.LogColor("[MAX_TEST] : AdNetworkAppLovin::ShowRewardedVideo[Showing]", Color.green);
//                 MaxSdk.ShowRewardedAd(this.RewardedAdUnitId);
//             }
//             else
//             {
//                 pxp.LogColor("[MAX_TEST] : AdNetworkAppLovin::ShowRewardedVideo[Ad not ready]", Color.green);
//             }
//         }
//
//         public void ShowInterstitialVideo()
//         {
//             if (MaxSdk.IsInterstitialReady(this.InterstitialAdUnitId))
//             {
//                 pxp.LogColor("[MAX_TEST] : AdNetworkAppLovin::ShowInterstitialVideo[Showing]", Color.green);
//                 MaxSdk.ShowInterstitial(this.InterstitialAdUnitId);
//             }
//             else
//             {
//                 pxp.LogColor("[MAX_TEST] : AdNetworkAppLovin::ShowInterstitialVideo[Ad not ready]", Color.green);
//             }
//         }
//
//         /// <summary>
//         /// 광고 준비 여부
//         /// </summary>
//         public bool IsRewardedVideoReady()
//         {
//             pxp.LogColor($"[MAX_TEST] : AdNetworkAppLovin::IsRewardedVideoReady[{MaxSdk.IsRewardedAdReady(this.RewardedAdUnitId)}]", Color.green);
//
//             return MaxSdk.IsRewardedAdReady(this.RewardedAdUnitId);
//         }
//
//         public bool IsInterstitialVideoReady()
//         {
//             pxp.LogColor($"[MAX_TEST] : AdNetworkAppLovin::IsInterstitialVideoReady[{MaxSdk.IsInterstitialReady(this.InterstitialAdUnitId)}]", Color.green);
//
//             return MaxSdk.IsInterstitialReady(this.InterstitialAdUnitId);
//         }
//
//         /// <summary>
//         /// 상태 체크
//         /// </summary>
//         public AdNetworkState UpdateCheckState()
//         {
//             if (this.readyRewardedVideoClosed)
//             {
//                 this.readyRewardedVideoClosed = false;
//
//                 if (this.readyRewardedVideoReward)
//                 {
//                     this.readyRewardedVideoReward = false;
//                     this.RequestRewardedVideo();
//                     return AdNetworkState.Rewarded;
//                 }
//                 else
//                 {
//                     this.RequestRewardedVideo();
//                     return AdNetworkState.Closed;
//                 }
//             }
//             else if (this.readyInterstitalClosed)
//             {
//                 this.RequestInterstitialVideo();
//                 this.readyInterstitalClosed = false;
//                 return AdNetworkState.Closed;
//             }
//
//             return AdNetworkState.None;
//         }
//
//         #endregion
//
//
//         #region protected
//
//         #endregion
//
//
//         #region private
//
//         private void OnSdkInitialized(MaxSdkBase.SdkConfiguration sdkConfiguration)
//         {
//             pxp.LogColor("[MAX_TEST] : AdNetworkAppLovin::OnSdkInitialized", Color.green);
//             this.IsSdkInitialized = true;
//
//             this.InitializeRewardedAds();
//             this.InitializeInterstitialAds();
//
//             MaxSdk.SetCreativeDebuggerEnabled(false);
//         }
//
//         #endregion
//
//
//         #region Rewarded Ad Methods
//
//         private void InitializeRewardedAds()
//         {
//             // callbacks with app event
//             MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += this.OnRewardedAdDisplayedEvent;
//             MaxSdkCallbacks.Rewarded.OnAdClickedEvent += this.OnRewardedAdClickedEvent;
//             MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += this.OnRewardedAdRevenuePaidEvent;
//             MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += this.OnAdRevenuePaidEvent;
//             MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += this.OnRewardedAdReceivedRewardEvent;
//
//             // Attach callbacks
//             MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += this.OnRewardedAdLoadedEvent;
//             MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += this.OnRewardedAdFailedEvent;
//             MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += this.OnRewardedAdFailedToDisplayEvent;
//             MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += this.OnRewardedAdDismissedEvent;
//
//             // Load the first RewardedAd
//             this.RequestRewardedVideo();
//         }
//
//         private void InitializeInterstitialAds()
//         {
//             // callbacks with app event
//             MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += this.OnInterstitialAdDisplayedEvent;
//             MaxSdkCallbacks.Interstitial.OnAdClickedEvent += this.OnInterstitialAdClickedEvent;
//             MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += this.OnInterstitialAdRevenuePaidEvent;
//             MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += this.OnAdRevenuePaidEvent;
//
//             // Attach callbacks
//             MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += this.OnInterstitialAdLoadedEvent;
//             MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += this.OnInterstitialAdFailedEvent;
//             MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += this.OnInterstitialAdFailedToDisplayEvent;
//             MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += this.OnInterstitialAdDismissedEvent;
//
//             // Load the first RewardedAd
//             this.RequestInterstitialVideo();
//         }
//
//         #endregion
//
//
//         #region Callbacks with app event - Rewarded
//
//         private async void OnRewardedAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
//         {
//             try
//             {
//                 var info = new CookAppsAdInfo()
//                 {
//                     mediation = EnumAdMediation.AppLovin,
//                     ad_network = adInfo.NetworkName,
//                     ad_type = EnumAdType.rewarded,
//                     ad_unit_id = adInfo.AdUnitIdentifier,
//                     ad_placement = adInfo.Placement,
//                     revenue = adInfo.Revenue,
//                 };
//                 CAppEvent.ReportAdClickedThread(info);
//                 await UniTask.SwitchToMainThread();
//
//                 AppsflyerManager.Inst.SendAdRvRequestedEvent("rewarded", adInfo.NetworkName);
//                 AppsflyerManager.Inst.SendAdIsRequestedEvent("rewarded", adInfo.NetworkName);
//                 AppsflyerManager.Inst.SendAdRvInitiatedEvent("rewarded", adInfo.NetworkName);
//             }
//             catch (Exception e)
//             {
//                 LogManager.CrashlyticsLogException(e);
//             }
//
//             Debug.Log("OnRewardedAdClickedEvent");
//         }
//
//         private async void OnRewardedAdDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
//         {
//             try
//             {
//                 var info = new CookAppsAdInfo()
//                 {
//                     mediation = EnumAdMediation.AppLovin,
//                     ad_network = adInfo.NetworkName,
//                     ad_type = EnumAdType.rewarded,
//                     ad_unit_id = adInfo.AdUnitIdentifier,
//                     ad_placement = adInfo.Placement,
//                     revenue = adInfo.Revenue,
//                 };
//                 CAppEvent.ReportAdStartThread(info);
//                 await UniTask.SwitchToMainThread();
//
//                 AppsflyerManager.Inst.SendAdRvCompletedEvent("rewarded", adInfo.NetworkName);
//                 AppsflyerManager.Inst.SendAdIsCompletedEvent("rewarded", adInfo.NetworkName);
//             }
//             catch (Exception e)
//             {
//                 LogManager.CrashlyticsLogException(e);
//             }
//
//             Debug.Log("OnRewardedAdDisplayedEvent");
//         }
//
//         private async void OnRewardedAdReceivedRewardEvent(string adUnitId, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo adInfo)
//         {
//             this.readyRewardedVideoReward = true;
//
//             try
//             {
//                 var info = new CookAppsAdInfo()
//                 {
//                     mediation = EnumAdMediation.AppLovin,
//                     ad_network = adInfo.NetworkName,
//                     ad_type = EnumAdType.rewarded,
//                     ad_unit_id = adInfo.AdUnitIdentifier,
//                     ad_placement = adInfo.Placement,
//                     revenue = adInfo.Revenue,
//                 };
//                 CAppEvent.ReportAdRewardThread(info);
//                 await UniTask.SwitchToMainThread();
//             }
//             catch (Exception e)
//             {
//                 LogManager.CrashlyticsLogException(e);
//             }
//
//             Debug.Log("OnRewardedAdReceivedRewardEvent");
//         }
//
//         private async void OnRewardedAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
//         {
//             try
//             {
//                 var info = new CookAppsAdInfo()
//                 {
//                     mediation = EnumAdMediation.AppLovin,
//                     ad_network = adInfo.NetworkName,
//                     ad_type = EnumAdType.rewarded,
//                     ad_unit_id = adInfo.AdUnitIdentifier,
//                     ad_placement = adInfo.Placement,
//                     revenue = adInfo.Revenue,
//                 };
//                 CAppEvent.ReportAdRevenuePaidThread(info);
//                 await UniTask.SwitchToMainThread();
//
//                 AppsflyerManager.Inst.SendAdViewEvent("rewarded", adInfo.NetworkName, "USD", adInfo.Revenue.ToString());
//             }
//             catch (Exception e)
//             {
//                 LogManager.CrashlyticsLogException(e);
//             }
//
//             Debug.Log($"OnRewardedAdRevenuePaidEvent");
//         }
//
//         #endregion
//
//
//
//         #region Callbacks with app event - Interstitial
//
//         private async void OnInterstitialAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
//         {
//             try
//             {
//                 var info = new CookAppsAdInfo()
//                 {
//                     mediation = EnumAdMediation.AppLovin,
//                     ad_network = adInfo.NetworkName,
//                     ad_type = EnumAdType.interstitial,
//                     ad_unit_id = adInfo.AdUnitIdentifier,
//                     ad_placement = adInfo.Placement,
//                     revenue = adInfo.Revenue,
//                 };
//                 CAppEvent.ReportAdClickedThread(info);
//                 await UniTask.SwitchToMainThread();
//
//                 AppsflyerManager.Inst.SendAdInterstitialRequestedEvent("interstitial", adInfo.NetworkName);
//                 AppsflyerManager.Inst.SendAdIsRequestedEvent("interstitial", adInfo.NetworkName);
//                 AppsflyerManager.Inst.SendAdInterstitialImpressionEvent("interstitial", adInfo.NetworkName);
//             }
//             catch (Exception e)
//             {
//                 LogManager.CrashlyticsLogException(e);
//             }
//
//             Debug.Log("OnRewardedAdClickedEvent");
//         }
//
//         private async void OnInterstitialAdDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
//         {
//             try
//             {
//                 var info = new CookAppsAdInfo()
//                 {
//                     mediation = EnumAdMediation.AppLovin,
//                     ad_network = adInfo.NetworkName,
//                     ad_type = EnumAdType.interstitial,
//                     ad_unit_id = adInfo.AdUnitIdentifier,
//                     ad_placement = adInfo.Placement,
//                     revenue = adInfo.Revenue,
//                 };
//                 CAppEvent.ReportAdStartThread(info);
//                 await UniTask.SwitchToMainThread();
//
//                 AppsflyerManager.Inst.SendAdInterstitialExitEvent("interstitial", adInfo.NetworkName);
//                 AppsflyerManager.Inst.SendAdIsCompletedEvent("interstitial", adInfo.NetworkName);
//             }
//             catch (Exception e)
//             {
//                 LogManager.CrashlyticsLogException(e);
//             }
//
//             Debug.Log("OnRewardedAdDisplayedEvent");
//         }
//
//         private async void OnInterstitialAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
//         {
//             try
//             {
//                 var info = new CookAppsAdInfo()
//                 {
//                     mediation = EnumAdMediation.AppLovin,
//                     ad_network = adInfo.NetworkName,
//                     ad_type = EnumAdType.interstitial,
//                     ad_unit_id = adInfo.AdUnitIdentifier,
//                     ad_placement = adInfo.Placement,
//                     revenue = adInfo.Revenue,
//                 };
//                 CAppEvent.ReportAdRevenuePaidThread(info);
//                 await UniTask.SwitchToMainThread();
//
//                 AppsflyerManager.Inst.SendAdViewEvent("interstitial", adInfo.NetworkName, "USD", adInfo.Revenue.ToString());
//             }
//             catch (Exception e)
//             {
//                 LogManager.CrashlyticsLogException(e);
//             }
//
//             Debug.Log($"OnRewardedAdRevenuePaidEvent");
//         }
//
//         private void OnAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo impressionData)
//         {
//             double revenue = impressionData.Revenue;
//             var impressionParameters = new[]
//             {
//                 new Firebase.Analytics.Parameter("ad_platform", "AppLovin"),
//                 new Firebase.Analytics.Parameter("ad_source", impressionData.NetworkName),
//                 new Firebase.Analytics.Parameter("ad_unit_name", impressionData.AdUnitIdentifier),
//                 new Firebase.Analytics.Parameter("ad_format", impressionData.AdFormat),
//                 new Firebase.Analytics.Parameter("value", revenue),
//                 new Firebase.Analytics.Parameter("currency", "USD"), // All AppLovin revenue is sent in USD
//             };
//
//             LogManager.AD_IMPRESSION("AppLovin", impressionData.NetworkName, impressionData.AdUnitIdentifier,
//                 impressionData.AdFormat, revenue, "USD");
//             // Firebase.Analytics.FirebaseAnalytics.LogEvent("ad_impression", impressionParameters);
//         }
//
//         #endregion
//
//
//
//         #region Callbacks common
//
//         /// <summary>
//         /// Loaded
//         /// </summary>
//         /// <param name="adUnitId"></param>
//         /// <param name="adInfo"></param>
//         private void OnRewardedAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
//         {
//             // Rewarded ad is ready to be shown. MaxSdk.IsRewardedAdReady(rewardedAdUnitId) will now return 'true'
//             Debug.Log("Rewarded ad loaded");
//             // Reset retry attempt
//             this.RewardedRetryAttempt = 0;
//         }
//
//         private void OnInterstitialAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
//         {
//             // Rewarded ad is ready to be shown. MaxSdk.IsRewardedAdReady(rewardedAdUnitId) will now return 'true'
//             Debug.Log("Rewarded ad loaded");
//             // Reset retry attempt
//             this.InterstitialRetryAttempt = 0;
//         }
//
//         /// <summary>
//         /// Failed
//         /// </summary>
//         private void OnRewardedAdFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo error)
//         {
//             OnRewardedAdFailedEventAsync(adUnitId, error).Forget();
//         }
//         private async UniTask OnRewardedAdFailedEventAsync(string adUnitId, MaxSdkBase.ErrorInfo error)
//         {
//             Debug.Log("Rewarded ad failed to load with error code: " + error.Code);
//             // Rewarded ad failed to load. We recommend retrying with exponentially higher delays.
//             this.RewardedRetryAttempt++;
//             double retryDelay = Math.Pow(2, this.RewardedRetryAttempt);
//
//             await UniTask.Delay(TimeSpan.FromSeconds((float) retryDelay));
//             RequestRewardedVideo();
//         }
//
//         private void OnInterstitialAdFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo error)
//         {
//             OnInterstitialAdFailedEventAsync(adUnitId, error).Forget();
//         }
//         private async UniTask OnInterstitialAdFailedEventAsync(string adUnitId, MaxSdkBase.ErrorInfo error)
//         {
//             Debug.Log("Interstitial ad failed to load with error code: " + error.Code);
//             // Rewarded ad failed to load. We recommend retrying with exponentially higher delays.
//             this.InterstitialRetryAttempt++;
//             double retryDelay = Math.Pow(2, this.InterstitialRetryAttempt);
//
//             await UniTask.Delay(TimeSpan.FromSeconds((float) retryDelay));
//             RequestInterstitialVideo();
//         }
//
//         /// <summary>
//         /// Failed to display
//         /// </summary>
//         /// <param name="id"></param>
//         /// <param name="error"></param>
//         /// <param name="adInfo"></param>
//         private void OnRewardedAdFailedToDisplayEvent(string id, MaxSdkBase.ErrorInfo error, MaxSdkBase.AdInfo adInfo)
//         {
//             OnRewardedAdFailedToDisplayEventAsync(id, error, adInfo).Forget();
//         }
//         private async UniTask OnRewardedAdFailedToDisplayEventAsync(string id, MaxSdkBase.ErrorInfo error, MaxSdkBase.AdInfo adInfo)
//         {
//             // Rewarded ad failed to display. We recommend loading the next ad
//             Debug.Log("Rewarded ad failed to display with error code: " + error.Code);
//             this.RewardedRetryAttempt++;
//             double retryDelay = Math.Pow(2, this.RewardedRetryAttempt);
//
//             await UniTask.Delay(TimeSpan.FromSeconds((float) retryDelay));
//             RequestRewardedVideo();
//         }
//
//         private void OnInterstitialAdFailedToDisplayEvent(string id, MaxSdkBase.ErrorInfo error, MaxSdkBase.AdInfo adInfo)
//         {
//             OnInterstitialAdFailedToDisplayEventAsync(id, error, adInfo).Forget();
//         }
//         private async UniTask OnInterstitialAdFailedToDisplayEventAsync(string id, MaxSdkBase.ErrorInfo error, MaxSdkBase.AdInfo adInfo)
//         {
//             // Rewarded ad failed to display. We recommend loading the next ad
//             Debug.Log("Interstitial ad failed to display with error code: " + error.Code);
//             this.InterstitialRetryAttempt++;
//             double retryDelay = Math.Pow(2, this.InterstitialRetryAttempt);
//
//             await UniTask.Delay(TimeSpan.FromSeconds((float) retryDelay));
//             RequestInterstitialVideo();
//         }
//
//
//         /// <summary>
//         /// Dismissed
//         /// </summary>
//         private void OnRewardedAdDismissedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
//         {
//             OnRewardedAdDismissedEventAsync(adUnitId, adInfo).Forget();
//         }
//         private async UniTask OnRewardedAdDismissedEventAsync(string adUnitId, MaxSdkBase.AdInfo adInfo)
//         {
//             // Rewarded ad is hidden. Pre-load the next ad
//             this.readyRewardedVideoClosed = true;
//             Debug.Log("OnRewardedAdDismissedEvent");
//             this.RewardedRetryAttempt++;
//             double retryDelay = Math.Pow(2, this.RewardedRetryAttempt);
//
//             await UniTask.Delay(TimeSpan.FromSeconds((float) retryDelay));
//             RequestRewardedVideo();
//         }
//
//         private void OnInterstitialAdDismissedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
//         {
//             OnInterstitialAdDismissedEventAsync(adUnitId, adInfo).Forget();
//         }
//         private async UniTask OnInterstitialAdDismissedEventAsync(string adUnitId, MaxSdkBase.AdInfo adInfo)
//         {
//             // Rewarded ad is hidden. Pre-load the next ad
//             this.readyInterstitalClosed = true;
//             Debug.Log("OnInterstitialAdDismissedEvent");
//             this.InterstitialRetryAttempt++;
//             double retryDelay = Math.Pow(2, this.InterstitialRetryAttempt);
//
//             await UniTask.Delay(TimeSpan.FromSeconds((float) retryDelay));
//             RequestInterstitialVideo();
//         }
//
//         #endregion
    }
}
