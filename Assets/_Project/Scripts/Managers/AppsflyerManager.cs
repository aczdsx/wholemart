using System;
using System.Collections.Generic;
using System.Globalization;
using AppsFlyerSDK;
using CookApps.Iap.Result;
using RabbitDog;
using UnityEngine;

public class AppsflyerManager : SingletonMonoBehaviour<AppsflyerManager>
{
    #region field - serialized

    #endregion


    #region field - normal

    private bool _isInitialized = false;

    #endregion


    #region Event - 인스톨 및 로그인

    /// <summary>
    /// 유저 인스톨
    /// </summary>
    public void MmpInstall()
    {
        if (Application.isEditor)
        {
            Log("af_install", null);
            return;
        }

        try
        {
            PlayerPrefs.SetInt("af_install", 1);
            AppsFlyer.sendEvent("af_install", null);
        }
        catch (Exception e)
        {
        }

    }

    /// <summary>
    /// 유저 UID 발급 시점에 최초 1회 호출
    /// </summary>
    public void MmpLogin()
    {
        if (Application.isEditor)
        {
            Log("af_login", null);
            return;
        }

        try
        {
            AppsFlyer.sendEvent(AFInAppEvents.LOGIN, null);
        }
        catch (Exception e)
        {
        }
    }

    #endregion


    #region Event - 결제

    /// <summary>
    /// 최초 결제
    /// </summary>
    /// <param name="product"></param>
    public void SendFirstTimePurchaseEvent(PurchaseResult product)
    {
        if (Application.isEditor)
        {
            Log("af_first_time_purchase", null);
            return;
        }

        try
        {
            var eventValues = new Dictionary<string, string>
            {
                { AFInAppEvents.CURRENCY, product.CurrencyCode },
                { AFInAppEvents.REVENUE, product.LocalizedPrice.ToString(CultureInfo.InvariantCulture) },
                { AFInAppEvents.QUANTITY, "1" },
                { AFInAppEvents.ORDER_ID, product.OrderId },
                { AFInAppEvents.RECEIPT_ID, product.Receipt },
            };
            AppsFlyer.sendEvent("af_first_time_purchase", eventValues);
        }
        catch (Exception e)
        {
        }
    }

    /// <summary>
    /// 결제
    /// </summary>
    /// <param name="product"></param>
    public void SendPurchaseEvent(PurchaseResult product)
    {
        if (Application.isEditor)
        {
            Log("af_purchase", null);
            return;
        }

        try
        {
            var eventValues = new Dictionary<string, string>
            {
                { AFInAppEvents.CURRENCY, product.CurrencyCode },
                { AFInAppEvents.REVENUE, product.LocalizedPrice.ToString(CultureInfo.InvariantCulture) },
                { AFInAppEvents.QUANTITY, "1" },
                { AFInAppEvents.ORDER_ID, product.OrderId },
                { AFInAppEvents.RECEIPT_ID, product.Receipt },
            };
            AppsFlyer.sendEvent(AFInAppEvents.PURCHASE, eventValues);
        }
        catch (Exception e)
        {
        }
    }

    /// <summary>
    /// 상점이 오픈될 때 (오퍼 상품 같은 개별 상품의 팝업은 포함하지 않는다.)
    /// 유저가 직접 오픈했을 때 + 자동으로 오픈되었을 때 모두를 포함
    /// </summary>
    /// <param name="product"></param>
    public void SendStoreOpenEvent()
    {
        if (Application.isEditor)
        {
            Log("ca_open_store", null);
            return;
        }

        try
        {
            var eventValues = new Dictionary<string, string>
            {
            };
            AppsFlyer.sendEvent("ca_open_store", eventValues);
        }
        catch (Exception e)
        {
        }
    }

    #endregion


    #region Event - 광고

    /// <summary>
    /// 광고 시청
    /// </summary>
    /// <param name="product"></param>
    public void SendAdViewEvent(string adType, string networkName, string currencyCode, string revenue)
    {
        if (Application.isEditor)
        {
            Log("af_ad_view", null);
            return;
        }

        try
        {
            var eventValues = new Dictionary<string, string>
            {
                { "af_adrev_ad_type", adType },
                { "af_adrev_network_name", networkName},
                { AFInAppEvents.CURRENCY, currencyCode },
                { AFInAppEvents.REVENUE, revenue },
            };
            AppsFlyer.sendEvent("af_ad_view", eventValues);
        }
        catch (Exception e)
        {
        }
    }

    /// <summary>
    /// ca_ad_interstitial_exit
    /// 게임 사용자에게 노출된 비보상형 전체화면 광고가 종료되고 게임 앱으로 돌아오는 즉시 (광고를 끝까지 시청했는지 여부와는 무관)
    /// </summary>
    /// <param name="product"></param>
    public void SendAdInterstitialExitEvent(string adType, string networkName)
    {
        if (Application.isEditor)
        {
            Log("ca_ad_interstitial_exit", null);
            return;
        }

        try
        {
            var eventValues = new Dictionary<string, string>
            {
                { "ad_type", adType },
                { "ad_rev_network_name", networkName},
            };
            AppsFlyer.sendEvent("ca_ad_interstitial_exit", eventValues);
        }
        catch (Exception e)
        {
        }
    }

    /// <summary>
    /// ca_ad_interstitial_impression
    /// 게임 사용자에게 비보상형 전체화면 광고가 노출되는 즉시
    /// </summary>
    /// <param name="product"></param>
    public void SendAdInterstitialImpressionEvent(string adType, string networkName)
    {
        if (Application.isEditor)
        {
            Log("ca_ad_interstitial_impression", null);
            return;
        }

        try
        {
            var eventValues = new Dictionary<string, string>
            {
                { "ad_type", adType },
                { "ad_rev_network_name", networkName},
            };
            AppsFlyer.sendEvent("ca_ad_interstitial_impression", eventValues);
        }
        catch (Exception e)
        {
        }
    }

    /// <summary>
    /// ca_ad_interstitial_requested
    /// 게임 사용자에게 노출시킬 전체화면 광고를 요청하는 즉시
    /// </summary>
    /// <param name="product"></param>
    public void SendAdInterstitialRequestedEvent(string adType, string networkName)
    {
        if (Application.isEditor)
        {
            Log("ca_ad_interstitial_requested", null);
            return;
        }

        try
        {
            var eventValues = new Dictionary<string, string>
            {
                { "ad_type", adType },
                { "ad_rev_network_name", networkName},
            };
            AppsFlyer.sendEvent("ca_ad_interstitial_requested", eventValues);
        }
        catch (Exception e)
        {
        }
    }

    /// <summary>
    /// ca_ad_rv_completed
    /// 게임 사용자가 보상형 광고 시청을 끝까지 완료하고 게임으로 돌아온 직후
    /// </summary>
    /// <param name="product"></param>
    public void SendAdRvCompletedEvent(string adType, string networkName)
    {
        if (Application.isEditor)
        {
            Log("ca_ad_rv_completed", null);
            return;
        }

        try
        {
            var eventValues = new Dictionary<string, string>
            {
                { "ad_type", adType },
                { "ad_rev_network_name", networkName},
            };
            AppsFlyer.sendEvent("ca_ad_rv_completed", eventValues);
        }
        catch (Exception e)
        {
        }
    }

    /// <summary>
    /// ca_ad_rv_initiated
    /// 게임 사용자가 보상형 광고 시청을 시작하는 즉시
    /// </summary>
    /// <param name="product"></param>
    public void SendAdRvInitiatedEvent(string adType, string networkName)
    {
        if (Application.isEditor)
        {
            Log("ca_ad_rv_initiated", null);
            return;
        }

        try
        {
            var eventValues = new Dictionary<string, string>
            {
                { "ad_type", adType },
                { "ad_rev_network_name", networkName},
            };
            AppsFlyer.sendEvent("ca_ad_rv_initiated", eventValues);
        }
        catch (Exception e)
        {
        }
    }

    /// <summary>
    /// ca_ad_rv_requested
    /// 게임 사용자가 보상형 광고 시청을 요청하는 즉시 (i.e. "시청하기" 버튼 클릭)
    /// </summary>
    /// <param name="product"></param>
    public void SendAdRvRequestedEvent(string adType, string networkName)
    {
        if (Application.isEditor)
        {
            Log("ca_ad_rv_requested", null);
            return;
        }

        try
        {
            var eventValues = new Dictionary<string, string>
            {
                { "ad_type", adType },
                { "ad_rev_network_name", networkName},
            };
            AppsFlyer.sendEvent("ca_ad_rv_requested", eventValues);
        }
        catch (Exception e)
        {
        }
    }

    /// <summary>
    /// ca_ad_is_requested
    /// 게임 사용자가 전면 광고를 시청을 요청하는 즉시
    /// </summary>
    /// <param name="product"></param>
    public void SendAdIsRequestedEvent(string adType, string networkName)
    {
        if (Application.isEditor)
        {
            Log("ca_ad_is_requested", null);
            return;
        }

        try
        {
            var eventValues = new Dictionary<string, string>
            {
                { "ad_type", adType },
                { "ad_rev_network_name", networkName},
            };
            AppsFlyer.sendEvent("ca_ad_is_requested", eventValues);
        }
        catch (Exception e)
        {
        }
    }

    /// <summary>
    /// ca_ad_is_completed
    /// 게임 사용자가 전면 광고를 시청을 끝까지 완료하고 게임으로 돌아온 직후
    /// </summary>
    /// <param name="product"></param>
    public void SendAdIsCompletedEvent(string adType, string networkName)
    {
        if (Application.isEditor)
        {
            Log("ca_ad_is_completed", null);
            return;
        }

        try
        {
            var eventValues = new Dictionary<string, string>
            {
                { "ad_type", adType },
                { "ad_rev_network_name", networkName},
            };
            AppsFlyer.sendEvent("ca_ad_is_completed", eventValues);
        }
        catch (Exception e)
        {
        }
    }

    #endregion


    #region Event - 스테이지

    /// <summary>
    /// 게임 사용자가 처음으로 N레벨을 플레이 할때
    /// </summary>
    /// <param name="product"></param>
    public void SendStageStartEvent(int stage)
    {
        if (Application.isEditor)
        {
            Log("ca_stage_start_" + stage, null);
            return;
        }

        try
        {
            var key = $"ca_stage_start_{stage}";

            var eventValues = new Dictionary<string, string>
            {
            };
            AppsFlyer.sendEvent(key, eventValues);
        }
        catch (Exception e)
        {
        }
    }

    #endregion


    #region Event - 리텐션

    /// <summary>
    /// 리텐션
    /// </summary>
    /// <param name="day"></param>
    public void SendRetentionEvent(int day)
    {
        if (Application.isEditor)
        {
            Log("ca_retention_d" + day, null);
            return;
        }

        try
        {
            var key = $"ca_retention_d{day}";
            var eventValues = new Dictionary<string, string>
            {
            };
            AppsFlyer.sendEvent(key, eventValues);
        }
        catch (Exception e)
        {
        }
    }

    #endregion


    #region public

    /// <summary>
    /// Appsflyer 초기화
    /// </summary>
    public void AppsflyerInit()
    {
        if (Application.isEditor)
        {
            return;
        }

        if (_isInitialized)
            return;

        // 초기화
#if UNITY_IOS
        AppsFlyer.initSDK("rpPWfG9Nbc8v2Rk7fYm783", "6752974657");
#else
        AppsFlyer.initSDK("rpPWfG9Nbc8v2Rk7fYm783", "");
#endif

        // customer user id (deviceUniqueIdentifier 사용)
        AppsFlyer.setCustomerUserId(SystemInfo.deviceUniqueIdentifier);

        // sdk 시작
        AppsFlyer.startSDK();

        _isInitialized = true;

        //유저 인스톨
        if (!PlayerPrefs.HasKey("af_install"))
        {
            MmpInstall();
        }
        MmpLogin();
    }

    private void Log(string key, Dictionary<string, string> eventValues)
    {
        var str = $"AppsflyerEvent:: {key}";

        if (eventValues != null)
        {
            foreach (var item in eventValues)
            {
                str += $"\n{item.Key} : {item.Value}";
            }
        }

        Debug.Log(str);
    }

    #endregion
}
