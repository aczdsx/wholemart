using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Firebase.Analytics;
using Firebase.Crashlytics;
using Firebase;
using Firebase.Extensions;
using CookApps.Analytics;
using Cysharp.Threading.Tasks;
using RabbitDog;
using WholeMart;

public partial class LogManager : SingletonMonoBehaviour<LogManager>
{
    #region 파이어베이스

#if !UNITY_EDITOR
    [RuntimeInitializeOnLoadMethod]
    public static void RuntimeInit()
    {
        if (IsFirebaseInitialized)
            return;

        if (IsFirebaseRuntimeInitialized)
            return;

        Debug.Log($"RuntimeInit::FirebaseApp");
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.Result == DependencyStatus.Available)
            {
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);

                var app = FirebaseApp.DefaultInstance;
                // NOTE : FirebaseAnalytics SetUser Property
                //FirebaseAnalytics.SetUserProperty("PLATFORM", Application.platform.ToString());
                //FirebaseAnalytics.SetUserProperty("APP_VERSION_CODE", Application.version);
                //FirebaseAnalytics.SetUserProperty("LANGUAGE", Application.systemLanguage.ToString());

                // NOTE : Crashlytics Custom
                Crashlytics.IsCrashlyticsCollectionEnabled = true;
                Crashlytics.SetCustomKey("version", Application.version);
#if __DEV
                Crashlytics.SetCustomKey("zone", "dev");
#else
                Crashlytics.SetCustomKey("zone", "live");
#endif

                Crashlytics.SetCustomKey("language", Application.systemLanguage.ToString());

                IsFirebaseRuntimeInitialized = true;
            }
            else
            {
                Debug.LogError("Could not resolve all Firebase dependencies: " + task.Result);
            }
        });
    }
#endif

    /// <summary>
    /// 파이어베이스 유저 ID 설정
    /// </summary>
    /// <param name="uid"></param>
    public static async void SetFirebaseSetUserID(string uid)
    {
        if (IsFirebaseInitialized)
        {
            return;
        }

        if (!IsFirebaseRuntimeInitialized)
        {
            await UniTask.WaitUntil(() => IsFirebaseRuntimeInitialized);
        }

        if (Application.platform is not (RuntimePlatform.Android or RuntimePlatform.IPhonePlayer))
        {
            Debug.LogWarning("Firebase is not run on unity editor");
            return;
        }

        // NOTE : 파이어 베이스에서 유저아이디로 이벤트를 찾아 낼수 있도록 디바이스 ID를 사용하지 않고 로그인 이후 UID를 설정 해주도록 로직 보강
        Crashlytics.SetUserId($"{uid}");
        IsFirebaseInitialized = true;

        Debug.Log("Firebase is IsInitialized");
    }

    /// <summary>
    /// 파이어베이스 CrashlyticsLog
    /// </summary>
    /// <param name="msg"></param>
    public static void CrashlyticsLog(string msg)
    {
        if (!IsFirebaseInitialized)
        {
            return;
        }

        Crashlytics.Log(msg);
    }

    /// <summary>
    /// 파이어베이스 CrashlyticsLog
    /// </summary>
    /// <param name="e"></param>
    public static void CrashlyticsLogException(Exception e)
    {
        if (!IsFirebaseInitialized)
        {
            Debug.LogError($"[ CrashlyticsLogException ] is not initialized");
            return;
        }

        Crashlytics.LogException(e);
    }

#if UNITY_2019_2_OR_NEWER
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReloadDomain()
    {
        IsFirebaseInitialized = false;
    }
#endif

    // <summary>
    /// 파이어베이스 이벤트
    /// </summary>
    /// <param name="eventName"></param>
    /// <param name="parameters"></param>
    private static void LogFirebaseEvent(string eventName, Dictionary<string, object> parameters = null)
    {
        if (!IsFirebaseInitialized)
        {
            return;
        }

        try
        {
            if (Application.platform is not (RuntimePlatform.Android or RuntimePlatform.IPhonePlayer))
            {
                return;
            }

            if (parameters == null)
            {
                FirebaseAnalytics.LogEvent(eventName);
            }
            else
            {
                var eventParams = ParseParameters(parameters);
                FirebaseAnalytics.LogEvent(eventName, eventParams);
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    #endregion 파이어베이스


    #region public

    /// <summary>
    /// APPEVENT_CRASH
    /// </summary>
    /// <param name="eventName"></param>
    public static void APPEVENT_CRASH(string eventName)
    {
        Debug.LogError($"APPEVENT_CRASH:: {eventName}");

        var parameters = new Dictionary<string, object>
        {
            ["name"] = eventName
        };

        ReportCustom("APPEVENT_CRASH", parameters);
        CrashlyticsLog(eventName);
    }

    #endregion


    #region private

    /// <summary>
    /// 파베 Init
    /// </summary>
    private static bool IsFirebaseRuntimeInitialized { get; set; }
    private static bool IsFirebaseInitialized { get; set; }

    /// <summary>
    /// 파베 Parameter Parse
    /// </summary>
    /// <param name="inst"></param>
    /// <returns></returns>
    private static Parameter[] ParseParameters(Dictionary<string, object> inst)
    {
        var parameters = new List<Parameter>();
        foreach (var i in inst)
        {
            try
            {
                parameters.Add(new Parameter(i.Key, i.Value.ToString()));
            }
            catch (Exception)
            {
                parameters.Add(new Parameter(i.Key, ""));
            }
        }

        return parameters.ToArray();
    }

    /// <summary>
    /// CAppEvent.ReportCustom 고정값 설정
    /// </summary>
    private static void SetCustomFixedValue()
    {
        // if (!PDManager.Inst.IsInitialized)
        // {
        //     return;
        // }
        //
        // //uid
        // CAppEvent.SetCustomFixedValue("user_id", GrpcManager.Uid);
        //
        // //uid
        // CAppEvent.SetCustomFixedValue("player_id", GrpcManager.Uid);
        //
        // //server
        // CAppEvent.SetCustomFixedValue("server", "WW");
        //
        // //누적 결제 횟수
        // CAppEvent.SetCustomFixedValue("pay_count", PDManager.Data.Shop.PayCount);
        //
        // //USD 가격으로 상품의 가격을 소수점 2째자리로 보냄 *반드시 두자리 1.1인 경우 1.10 으로 전송
        // CAppEvent.SetCustomFixedValue("pay_amount", Math.Round(PDManager.Data.Shop.GetTotalPurchasePrice(), 2).ToString("N2"));
        //
        // //광고 시청 횟수
        // CAppEvent.SetCustomFixedValue("ad_count", PDManager.Data.Info.AdWatchCount);
        //
        // //누적 플레이 타임(분), 세션타임과 다른 값
        // CAppEvent.SetCustomFixedValue("total_play_time", PDManager.Data.Info.TotalPlaySec / 60);
        //
        // //몇 번째 접속인지
        // CAppEvent.SetCustomFixedValue("total_session_count", PDManager.Data.Info.TotalSessionCount);
        //
        // //실제 유저가 접속한 횟수를 카운트 (가입 이후 접속한 모든 일 수)
        // CAppEvent.SetCustomFixedValue("daily_visit_count", PDManager.Data.Info.DailyVisitCount);
        //
        // //현재 스테이지 (플레이 할 수 있는 가장 높은 진행도의 스테이지)
        // CAppEvent.SetCustomFixedValue("best_stage", Math.Clamp(PDManager.Data.Stage.ClearedStage + 1, 1, PDManager.Data.Stage.MaxStage));
        //
        // //현재 플레이 중인 스테이지(레벨), 인게임이 아닌 경우 (로비 등) 0
        // CAppEvent.SetCustomFixedValue("current_stage", Facade.IsGameStart ? Facade.stage : 0);
        //
        // //플레이어의 "로컬 타임" 기준 요일
        // CAppEvent.SetCustomFixedValue("time_stamp_day", (int) DateTime.Now.DayOfWeek);
        //
        // //현재 스펙 정보
        // CAppEvent.SetCustomFixedValue("current_spec_id", GrpcManager.Instance.Spec.GetCachedVersion(Tech.Hive.V1.SpecType.Game));
        //
        // //AB테스트 정보
        // CAppEvent.SetCustomFixedValue("ab_test_tag", ABTestWrapper.Inst.GetGroup().ToString());
        //
        // CAppEvent.SetCustomFixedValue("current_coin", (int) ItemSystem.GetAmount(eItem.GOLD));
        // CAppEvent.SetCustomFixedValue("current_heart", (int) ItemSystem.GetAmount(eItem.HEART));
    }

    /// <summary>
    /// ReportCustom
    /// </summary>
    /// <param name="eventName"></param>
    /// <param name="parameters"></param>
    private static void ReportCustom(string eventName, Dictionary<string, object> parameters)
    {
        CAppEvent.ReportCustom(eventName, parameters);

        LogFirebaseEvent(eventName, parameters);
        EventDebugLog(eventName, parameters);
    }

    /// <summary>
    /// 에디터 확인용 로그
    /// </summary>
    /// <param name="msg"></param>
    /// <param name="parameters"></param>
    private static void EventDebugLog(string msg, Dictionary<string, object> parameters = null)
    {
#if !UNITY_EDITOR
        return;
#endif
        if (null != parameters)
        {
            StringBuilder sb = new();
            sb.AppendLine($"{msg} ");
            foreach (var param in parameters)
            {
                sb.AppendLine($"\t({param.Key} - {param.Value})");
            }

            Debug.Log($"<color=cyan>[ APP_EVENT ]</color> \n-> {sb}");
        }
        else
        {
            Debug.Log($"<color=cyan>[ APP_EVENT ]</color> \n-> {msg}");
        }
    }

    #endregion

    protected void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            //앱 백그라운드에 들어갔을때 버퍼에 담겨 있는 이벤트 즉시 전송
            CAppEvent.FlushBuffer();
        }
    }

    #region 퍼널

    public static void progress(int step)
    {
        // var isFirstPlay = GrpcManager.IsNewUser;
        Dictionary<string, object> parameters = null;
        try
        {
            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["step"] = step;
            // parameters["isFirstPlay"] = isFirstPlay;

            ReportCustom("progress", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("progress");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    public static void loading_progress(int step)
    {
        try
        {
            // var time = (int) (DateTime.UtcNow.TotalSeconds() - SplashManager.LoadingStartUnixSec);
            // SplashManager.RESPONSE_OK_COUNT++;
            //
            // CAppEvent.ReportLoadingProgress(step, time, SplashManager.RESPONSE_OK_COUNT, SplashManager.RESPONSE_FAIL_COUNT);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("loading_progress");
        }
    }

    #endregion


    #region 골통 앱이벤트

    public static void play_count()
    {
        Dictionary<string, object> parameters = null;
        try
        {
            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();

            ReportCustom("play_count", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("play_count");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    public static void inapp_purchase_failed(
        CookApps.Iap.FailReason reason, // 실패 발생 원인
        string at, // 결제 시도 위치
        string id, // 결제 시도 상품
        string order_id) // 오더 번호(영수증 id, 존재시)
    {
        try
        {
            SetCustomFixedValue();
            CAppEvent.ReportInAppPurchaseFailed((UnityEngine.Purchasing.PurchaseFailureReason) reason.Code, id, at, order_id);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("inapp_purchase_failed");
        }
    }

    #endregion


    #region 스테이지(레벨) 진행

    internal static void STAGE_END(
        string result, // 종료 이유FMF WJSTHD
        int result_grade, // 클리어 별 갯수. 실패시 0
        string fail_type, // 실패 원인
        int total_try_count, // 이전에 이 스테이지를 시도했던 카운트 (최초 시도시 1)
        int try_count_in_a_session, // 한 세션 내에 해당 스테이지를 몇번째 도전하고 있는지 (최초 시도시 1)
        int playtime_in_seconds, // 플레이어가 해당 스테이지을 플레이 한 시간 (초 단위, 반올림)
        int streak_bonus, // 연승 보너스 상태 표시 (현재 결과 포함)
        int streak_bonus_grade, // 연승에 따른 보너스 단계 표시
        int fever_activated, // 피버가 발동한 횟수
        int fever_time, // 피버가 발동한 시간
        int fever_bomb, // 피버타임 중에 삼킨 폭탄 갯수
        int item_speedUp_used, // 1번 아이템 사용 개수
        int item_magnifier_used, // 2번 아이템 사용 개수
        int item_shrink_used, // 3번 아이템 사용 개수
        int item_stopWatch_used, // 4번 아이템 사용 개수
        int total_item_used, // 게임 중 사용된 총 인 게임 아이템
        int countinue_count, // 이어하기 사용 횟수
        int moves_left, // 현재 남은 시간 (초 단위, 반올림)
        int goals_left_type_count, // 남은 클리어 목표의 가짓수
        int goals_left, // 남은 클리어 목표의 수. 클리어시 0
        string event_goods_earned, // 게임 중 얻은 이벤트 재화(획득후 클리어 하여 아웃게임에서 교환되는 재화)의 종류와 각각의 갯수
        string booster_goods_earned, // 게임 중 얻은 부스터 류(획득시 인게임에서만 영향을 주는 아이템)의 종류와 각각의 갯수
        int coin_earned, // 이 결과로 인해 플레이어가 획득하게 된 코인 양
        int user_coin_balance) // 플레이어가 소지한 코인 양
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["result"] = result;
            parameters["result_grade"] = result_grade;
            parameters["fail_type"] = fail_type;
            parameters["total_try_count"] = total_try_count;
            parameters["try_count_in_a_session"] = try_count_in_a_session;
            parameters["playtime_in_seconds"] = playtime_in_seconds;
            parameters["streak_bonus"] = streak_bonus;
            parameters["streak_bonus_grade"] = streak_bonus_grade;
#if !WHOLE_MART
            parameters["fever_activated"] = fever_activated;
            parameters["fever_time"] = fever_time;
            parameters["fever_bomb"] = fever_bomb;
            parameters["item_speedUp_used"] = item_speedUp_used;
            parameters["item_magnifier_used"] = item_magnifier_used;
            parameters["item_shrink_used"] = item_shrink_used;
            parameters["item_stopWatch_used"] = item_stopWatch_used;
#else
            parameters["item_1_used"] = item_speedUp_used;
            parameters["item_2_used"] = item_magnifier_used;
            parameters["item_3_used"] = item_shrink_used;
            parameters["item_4_used"] = item_stopWatch_used;
#endif
            parameters["total_item_used"] = total_item_used;
            parameters["countinue_count"] = countinue_count;
            parameters["moves_left"] = moves_left;
            parameters["goals_left_type_count"] = goals_left_type_count;
            parameters["goals_left"] = goals_left;
            parameters["event_goods_earned"] = event_goods_earned;
            parameters["booster_goods_earned"] = booster_goods_earned;
            parameters["coin_earned"] = coin_earned;
            parameters["user_coin_balance"] = user_coin_balance;

            ReportCustom("STAGE_END", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("STAGE_END");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void STAGE_START(
        string difficulty, // 난이도 순서_난이도 이름 (난이도 구별 없는 경우, 0_Normal 사용)
        int total_booster_used, // 스테이지 스타트시 세팅된 모든 부스터 갯수
        int total_bomb_used, // 스테이지 스타트 시 세팅된 모든 폭탄 갯수
        int is_booster_1_used, // 세팅 안함 = 0, 세팅함 = 1, 무제한버프상태 = 2
        int is_booster_2_used, // 세팅 안함 = 0, 세팅함 = 1, 무제한버프상태 = 2
        int total_try_count, // 이전에 이 스테이지를 시도했던 모든 카운트 (최초 시도시 1)
        int try_count_in_a_session, // 한 세션 내에 해당 스테이지를 몇 번째 도전하는지 (최초 시도시 1)
        int streak_bonus, // 스테이지 시작시 연승 횟수 얼마인지 표시
        int streak_bonus_grade, // 연승에 따른 보너스 단계 표시
        int user_coin_balance, // 플레이어가 소지한 코인 양
        string dynamic_type, // 사용된 다이나믹 타입
        string dynamic_value // 다이나믹으로 제거되거나 추가된 아이템의 값
    )
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["difficulty"] = difficulty;
            parameters["total_booster_used"] = total_booster_used;
            // parameters["total_bomb_used"] = total_bomb_used;
            parameters["is_booster_1_used"] = is_booster_1_used;
            parameters["is_booster_2_used"] = is_booster_2_used;
            parameters["total_try_count"] = total_try_count;
            parameters["try_count_in_a_session"] = try_count_in_a_session;
            parameters["streak_bonus"] = streak_bonus;
            parameters["streak_bonus_grade"] = streak_bonus_grade;
            parameters["user_coin_balance"] = user_coin_balance;
            // parameters["dynamic_type"] = dynamic_type;
            // parameters["dynamic_value"] = dynamic_value;

            ReportCustom("STAGE_START", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("STAGE_START");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void STAGE_CONTINUE(
        string difficulty, // 난이도 순서_난이도 이름 (난이도 구별 없는 경우, 0_Normal 사용)
        string fail_type, // 컨티뉴를 하게된 실패 원인
        int continue_in_a_row, // 이번 플레이에서 연속 몇번째 이어하기 인지
        int cost, // 이어하기를 위해 사용한 자원의 양.광고 시청의 경우 0
        int total_try_count, // 이전에 이 스테이지를 시도했던 모든 카운트(최초 시도시 1)
        int try_count_in_a_session, // 한 세션 내에 해당 스테이지를 몇 번째 도전하는지(최초 시도시 1)
        int user_coin_balance) // 플레이어가 소지한 코인 양
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["difficulty"] = difficulty;
            parameters["fail_type"] = fail_type;
            parameters["continue_in_a_row"] = continue_in_a_row;
            parameters["cost"] = cost;
            parameters["total_try_count"] = total_try_count;
            parameters["try_count_in_a_session"] = try_count_in_a_session;
            parameters["user_coin_balance"] = user_coin_balance;

            ReportCustom("STAGE_CONTINUE", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("STAGE_CONTINUE");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    #endregion


    #region 획득&소모

    internal static void HARD_CURRENCY_EARNED(
    eItem type, // 하드커런시 명칭
    string amount, // 획득량
    uint property, // 직전 보유량
    uint property_result, // 현재 보유량(획득 이나 소비 이후 보유량)
    string at, // 위치
    string at_detail) // 위치_상세(없을 경우 at과 동일한 값)
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
#if WHOLE_MART
            parameters["type"] = type.ToWholeMartString();
#else
            parameters["type"] = type;
#endif
            parameters["amount"] = amount;
            parameters["property"] = property;
            parameters["property_result"] = property_result;
            parameters["at"] = at;
            parameters["at_detail"] = at_detail;

            ReportCustom("HARD_CURRENCY_EARNED", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("HARD_CURRENCY_EARNED");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void HARD_CURRENCY_SPENT(
        eItem type, // 하드커런시 명칭
        string amount, // 획득량
        uint property, // 직전 보유량
        uint property_result, // 현재 보유량(획득 이나 소비 이후 보유량)
        string at, // 위치
        string at_detail) // 위치_상세(없을 경우 at과 동일한 값)
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
#if WHOLE_MART
            parameters["type"] = type.ToWholeMartString();
#else
            parameters["type"] = type;
#endif
            parameters["amount"] = amount;
            parameters["property"] = property;
            parameters["property_result"] = property_result;
            parameters["at"] = at;
            parameters["at_detail"] = at_detail;

            ReportCustom("HARD_CURRENCY_SPENT", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("HARD_CURRENCY_SPENT");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void ENERGY_EARNED(
        eItem type, // 하드커런시 명칭
        string amount, // 획득량
        uint property, // 직전 보유량
        uint property_result, // 현재 보유량(획득 이나 소비 이후 보유량)
        uint free_time, // 시간제한이 있는 무한 에너지의 경우, 부여된 시간을 초단위로 반올림하여 전송. 이외의 경우 0을 전송한다.
        uint free_time_result, // 시간 제한 무한 에너지의 추가된 시간이 기존 잔여 시간에 합쳐진 결과값을 표시한다. (초 단위 반올림)
        string at, // 위치
        string at_detail) // 위치_상세(없을 경우 at과 동일한 값)
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
#if WHOLE_MART
            parameters["type"] = type.ToWholeMartString();
#else
            parameters["type"] = type;
#endif
            parameters["amount"] = amount;
            parameters["property"] = property;
            parameters["property_result"] = property_result;
            parameters["free_time"] = free_time;
            parameters["free_time_result"] = free_time_result;
            parameters["at"] = at;
            parameters["at_detail"] = at_detail;

            ReportCustom("ENERGY_EARNED", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("ENERGY_EARNED");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void ENERGY_USED(
        eItem type, // 하드커런시 명칭
        string amount, // 획득량
        uint property, // 직전 보유량
        uint property_result, // 현재 보유량(획득 이나 소비 이후 보유량)
        uint free_time, // 시간제한이 있는 무한 에너지의 경우, 부여된 시간을 초단위로 반올림하여 전송. 이외의 경우 0을 전송한다.
        uint free_time_remain, // 시간 제한 무한 에너지의 추가된 시간이 기존 잔여 시간에 합쳐진 결과값을 표시한다. (초 단위 반올림)
        string at, // 위치
        string at_detail) // 위치_상세(없을 경우 at과 동일한 값)
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
#if WHOLE_MART
            parameters["type"] = type.ToWholeMartString();
#else
            parameters["type"] = type;
#endif
            parameters["amount"] = amount;
            parameters["property"] = property;
            parameters["property_result"] = property_result;
            parameters["free_time"] = free_time;
            parameters["free_time_remain"] = free_time_remain;
            parameters["at"] = at;
            parameters["at_detail"] = at_detail;

            ReportCustom("ENERGY_USED", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("ENERGY_USED");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void INGAME_ITEM_EARNED(
        eItem type, // 하드커런시 명칭
        string amount, // 획득량
        uint property, // 직전 보유량
        uint property_result, // 현재 보유량(획득 이나 소비 이후 보유량)
        string at, // 위치
        string at_detail) // 위치_상세(없을 경우 at과 동일한 값)
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
#if WHOLE_MART
            parameters["type"] = type.ToWholeMartString();
#else
            parameters["type"] = type;
#endif
            parameters["amount"] = amount;
            parameters["property"] = property;
            parameters["property_result"] = property_result;
            parameters["at"] = at;
            parameters["at_detail"] = at_detail;

            ReportCustom("INGAME_ITEM_EARNED", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("INGAME_ITEM_EARNED");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void INGAME_ITEM_SPENT(
        eItem type, // 하드커런시 명칭
        string amount, // 획득량
        uint property, // 직전 보유량
        uint property_result, // 현재 보유량(획득 이나 소비 이후 보유량)
        int item_use_sequence, // 이번 스테이지에서 몇 번째로 사용된 아이템인지?
        string at, // 위치
        string at_detail) // 위치_상세(없을 경우 at과 동일한 값)
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
#if WHOLE_MART
            parameters["type"] = type.ToWholeMartString();
#else
            parameters["type"] = type;
#endif
            parameters["amount"] = amount;
            parameters["property"] = property;
            parameters["property_result"] = property_result;
            parameters["item_use_sequence"] = item_use_sequence;
            parameters["at"] = at;
            parameters["at_detail"] = at_detail;

            ReportCustom("INGAME_ITEM_SPENT", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("INGAME_ITEM_SPENT");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void BOOSTER_ITEM_EARNED(
        eItem type, // 하드커런시 명칭
        string amount, // 획득량
        uint property, // 직전 보유량
        uint property_result, // 현재 보유량(획득 이나 소비 이후 보유량)
        uint free_time, // 시간제한이 있는 무한 에너지의 경우, 부여된 시간을 초단위로 반올림하여 전송. 이외의 경우 0을 전송한다.
        uint free_time_result, // 시간 제한 무한 에너지의 추가된 시간이 기존 잔여 시간에 합쳐진 결과값을 표시한다. (초 단위 반올림)
        string at, // 위치
        string at_detail) // 위치_상세(없을 경우 at과 동일한 값)
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
#if WHOLE_MART
            parameters["type"] = type.ToWholeMartString();
#else
            parameters["type"] = type;
#endif
            parameters["amount"] = amount;
            parameters["property"] = property;
            parameters["property_result"] = property_result;
            parameters["free_time"] = free_time;
            parameters["free_time_result"] = free_time_result;
            parameters["at"] = at;
            parameters["at_detail"] = at_detail;

            ReportCustom("BOOSTER_ITEM_EARNED", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("BOOSTER_ITEM_EARNED");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void BOOSTER_ITEM_USED(
        eItem type, // 하드커런시 명칭
        string amount, // 획득량
        uint property, // 직전 보유량
        uint property_result, // 현재 보유량(획득 이나 소비 이후 보유량)
        uint free_time, // 시간제한이 있는 무한 에너지의 경우, 부여된 시간을 초단위로 반올림하여 전송. 이외의 경우 0을 전송한다.
        uint free_time_remain, // 시간 제한 무한 에너지의 추가된 시간이 기존 잔여 시간에 합쳐진 결과값을 표시한다. (초 단위 반올림)
        string at, // 위치
        string at_detail) // 위치_상세(없을 경우 at과 동일한 값)
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
#if WHOLE_MART
            parameters["type"] = type.ToWholeMartString();
#else
            parameters["type"] = type;
#endif
            parameters["amount"] = amount;
            parameters["property"] = property;
            parameters["property_result"] = property_result;
            parameters["free_time"] = free_time;
            parameters["free_time_remain"] = free_time_remain;
            parameters["at"] = at;
            parameters["at_detail"] = at_detail;

            ReportCustom("BOOSTER_ITEM_USED", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("BOOSTER_ITEM_USED");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void BENEFIT_EARNED(
        eItem type, // 하드커런시 명칭
        string amount, // 획득량
        uint property, // 직전 보유량
        uint property_result, // 현재 보유량(획득 이나 소비 이후 보유량)
        uint free_time, // 시간제한이 있는 무한 에너지의 경우, 부여된 시간을 초단위로 반올림하여 전송. 이외의 경우 0을 전송한다.
        uint free_time_result, // 시간 제한 무한 에너지의 추가된 시간이 기존 잔여 시간에 합쳐진 결과값을 표시한다. (초 단위 반올림)
        string at, // 위치
        string at_detail) // 위치_상세(없을 경우 at과 동일한 값)
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
#if WHOLE_MART
            parameters["type"] = type.ToWholeMartString();
#else
            parameters["type"] = type;
#endif
            parameters["amount"] = amount;
            parameters["property"] = property;
            parameters["property_result"] = property_result;
            parameters["free_time"] = free_time;
            parameters["free_time_result"] = free_time_result;
            parameters["at"] = at;
            parameters["at_detail"] = at_detail;

            ReportCustom("BENEFIT_EARNED", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("BENEFIT_EARNED");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    #endregion


    #region 아웃게임 & 이벤트

    internal static void ITEM_MILESTONE_PROGRESS(
        int step, // 최초 시작시 0 전송
        int time_remain_seconds, // 이벤트 잔여 시간(초)
        string event_name, // 시즌제 이벤트의 명칭
        string event_type, // 이벤트 관련 추가 정보.기름통 대작전의 경우, 평일 이벤트인지 주말 이벤트인지 기록
        string reward_type // 단계 달성시 획득한 아이템에 대한 간단한 정보.최초 시작시에는 None
    )
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["step"] = step;
            parameters["time_remain_seconds"] = time_remain_seconds;
            parameters["event_name"] = event_name;
            parameters["event_type"] = event_type;
            parameters["reward_type"] = reward_type;

            ReportCustom("ITEM_MILESTONE_PROGRESS", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("ITEM_MILESTONE_PROGRESS");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void SEASON_PASS_PROGRESS(
    int step, // 최초 시작시 0 전송. 31 이상 반복 달성시, 단계값을 계속 올려줌(어디까지 하는지 보기 위함)
    int time_remain_minutes, // 시즌 잔여 시간(분), 초단위 이하 버림
    string pass_type, // 익스프레스 패스 활성화인지 아니면 그냥 무료 사용자인지 구분
    int remaining_prize // 시즌 패스 상품을 제 때 받아가고 있는지 확인하기 위함, 시즌패스 별 아이콘 좌측 상단의 숫자를 전송하면 됨
    )
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["step"] = step;
            parameters["time_remain_minutes"] = time_remain_minutes;
            parameters["pass_type"] = pass_type;
            parameters["remaining_prize"] = remaining_prize;

            ReportCustom("SEASON_PASS_PROGRESS", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("SEASON_PASS_PROGRESS");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void RACE_START(
        string race_id, // 레이스 구분자
        int chapter, // 레이스 시작시 유저의 현재 챕터
        int participants, // 유저를 포함한 모든 참여 유저의 수
        string persona, // 유저를 제외한 모든 참여 유저의 페르소나. 세미콜론으로 각각 구분
        int goal_amount, // 최종 획득 목표 재화의 수
        int time_remain_minutes // 이벤트 잔여 시간(분), 초단위 이하 버림
    )
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["race_id"] = race_id;
            parameters["chapter"] = chapter;
            parameters["participants"] = participants;
            parameters["persona"] = persona;
            parameters["goal_amount"] = goal_amount;
            parameters["time_remain_minutes"] = time_remain_minutes;

            ReportCustom("RACE_START", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("RACE_START");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void RACE_CHANGE(
        string race_id, // 레이스 구분자
        string type, // 앞서면 pass, 뒤쳐지면 fall
        int rank_before, // 이전 순위
        int rank_current, // 현재 순위
        int participants, // 유저를 포함한 모든 참여 유저의 수
        string persona, // 유저를 제외한 모든 참여 유저의 페르소나. 세미콜론으로 각각 구분
        int amount, // 현재 유저 보유 재화의 수 (직전 획득량 포함)
        int goal_amount, // 최종 획득 목표 재화의 수
        int time_remain_minutes // 이벤트 잔여 시간(분), 초단위 이하 버림
    )
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["race_id"] = race_id;
            parameters["type"] = type;
            parameters["rank_before"] = rank_before;
            parameters["rank_current"] = rank_current;
            parameters["participants"] = participants;
            parameters["persona"] = persona;
            parameters["amount"] = amount;
            parameters["goal_amount"] = goal_amount;
            parameters["time_remain_minutes"] = time_remain_minutes;

            ReportCustom("RACE_CHANGE", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("RACE_CHANGE");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void RACE_END(
        string race_id, // 레이스 구분자
        int user_rank, // 최종 유저 랭킹
        string rank_1_persona, // 1등 유저의 페르소나.유저는 user
        string rank_2_persona, // 1등 유저의 페르소나.유저는 user
        string rank_3_persona, // 1등 유저의 페르소나.유저는 user
        int chapter, // 레이스 종료시 유저의 현재 챕터
        int participants, // 유저를 포함한 모든 참여 유저의 수
        string persona, // 유저를 제외한 모든 참여 유저의 페르소나. 세미콜론으로 각각 구분
        int time_remain_minutes // 이벤트 잔여 시간(분), 초단위 이하 버림
    )
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["race_id"] = race_id;
            parameters["user_rank"] = user_rank;
            parameters["rank_1_persona"] = rank_1_persona;
            parameters["rank_2_persona"] = rank_2_persona;
            parameters["rank_3_persona"] = rank_3_persona;
            parameters["chapter"] = chapter;
            parameters["participants"] = participants;
            parameters["persona"] = persona;
            parameters["time_remain_minutes"] = time_remain_minutes;

            ReportCustom("RACE_END", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("RACE_END");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    #endregion


    #region 유저히스토리

    internal static void LOGIN()
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();

            ReportCustom("LOGIN", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("LOGIN");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void STATE_INFO(
        int user_coin_balance, // 플레이어가 소지한 코인 양
        int hole_pass_level) // 패스 보상 레벨
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["user_coin_balance"] = user_coin_balance;
            parameters["hole_pass_level"] = hole_pass_level;

            ReportCustom("STATE_INFO", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("STATE_INFO");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }


    #endregion


    #region 결제 & Ads

    internal static void IN_APP_PURCHASE(
        string price, // USD 가격으로 상품의 가격
        string at, // 로비 팝업, 상점, 인게임내부 등등 결제 일어난 UI 위치 레이블(POP_OPEN과 TAB_OPEN의 type값 동일)
        string at_detail, // 상세 위치	"at이 팝업일 시 : 이미지 이름
        string at_loc, // 위치  popup/shop
        string shop_id,
        string type, // cash / premium_currency 어떤 재화로 구매했는지
        string order_id) // 영수증 id 전송
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["price"] = price;
            parameters["at"] = at;
            parameters["at_detail"] = at_detail;
            parameters["at_loc"] = at_loc;
            parameters["shop_id"] = shop_id;
            parameters["type"] = type;
            parameters["order_id"] = order_id;

            ReportCustom("IN_APP_PURCHASE", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("IN_APP_PURCHASE");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void IAP_POPUP_OPEN(
        string reason, // click : 직접 클릭해서 노출되었을 경우, auto : 어떤 기준을 충족해서 자동으로 노출되었을 경우
        string type, // purchase_pop : 결제가능한팝업, shop_move_pop : 상점으로 이동시키는팝업
        string id, // 팝업id
        string shop_id, // 팝업에서 구매 가능한 상품id (없는경우 default, 상품이 여러개인 경우 default)
        string purchase) // 구매해서 닫혔으면 1, 닫기해서 닫혔으면 0
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["reason"] = reason;
            parameters["type"] = type;
            parameters["id"] = id;
            parameters["shop_id"] = shop_id;
            parameters["purchase"] = purchase;

            ReportCustom("IAP_POPUP_OPEN", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("IAP_POPUP_OPEN");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void PURCHASE_BUTTON_CLICKED(
        string shop_id,
        string at_loc, //"구매한 위치 (shop, popup) popup : 상점내부에서 뜨는 상품안내 팝업이 아닙니다. 결제관련팝업 참고"
        string at_detail) //상세 위치 (팝업인 경우 팝업이미지이름,  shop인 경우 shop의 routre_detail값)
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["shop_id"] = shop_id;
            parameters["at_loc"] = at_loc;
            parameters["at_detail"] = at_detail;

            ReportCustom("PURCHASE_BUTTON_CLICKED", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("PURCHASE_BUTTON_CLICKED");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void AD_START(
        string ad_type, // 광고 타입
        string at // 광고 시청 위치
    )
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["ad_type"] = ad_type;
            parameters["at"] = at;

            ReportCustom("AD_START", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("AD_START");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void AD_REWARD(
        string ad_type, // 광고 타입
        string at, // 광고 시청 위치
        string reward, // 리워드 타입. (없는 경우 None)
        string reward_amount // 리워드 수량
    )
    {
        Dictionary<string, object> parameters = null;
        try
        {
            var count = UnityEngine.PlayerPrefs.GetInt($"{ad_type}_{at}", 0);
            count++;
            UnityEngine.PlayerPrefs.SetInt($"{ad_type}_{at}", count);
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["ad_type"] = ad_type;
            parameters["at"] = at;
            parameters["reward"] = reward;
            parameters["reward_amount"] = reward_amount;
            parameters["at_cumulative_count"] = count;

            ReportCustom("AD_REWARD", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("AD_REWARD");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void AD_FAIL(
        string ad_type, // 광고 타입
        string at // 광고 시청 위치
    )
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["ad_type"] = ad_type;
            parameters["at"] = at;

            ReportCustom("AD_FAIL", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("AD_FAIL");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    internal static void AD_IMPRESSION(
        string ad_platform, // 광고 플레폼
        string ad_source, // 광고 네트워크 네임
        string ad_unit_name, // 광고 식별자
        string ad_format, // 광고 포멧
        double value, // 광고 시청 위치
        string currency // 광고 시청 위치
    )
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["ad_platform"] = ad_platform;
            parameters["ad_source"] = ad_source;
            parameters["ad_unit_name"] = ad_unit_name;
            parameters["ad_format"] = ad_format;
            parameters["value"] = value;
            parameters["currency"] = currency;

            ReportCustom("ad_impression", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("ad_impression");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    #endregion


    #region 커스텀

    internal static void ISSUE_CHECK(
        string type
    )
    {
        Dictionary<string, object> parameters = null;
        try
        {
            SetCustomFixedValue();

            parameters = UnityEngine.Pool.DictionaryPool<string, object>.Get();
            parameters.Clear();
            parameters["type"] = type;

            ReportCustom("ISSUE_CHECK", parameters);
        }
        catch (Exception e)
        {
            APPEVENT_CRASH("ISSUE_CHECK");
        }
        finally
        {
            if (parameters != null) UnityEngine.Pool.DictionaryPool<string, object>.Release(parameters);
        }
    }

    #endregion
}
