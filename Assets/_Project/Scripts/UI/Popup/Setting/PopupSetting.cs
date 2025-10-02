
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using WholeMart;
using WholeMart.Common;
using WholeMart.UI;

public static class SettingOptions
{
    public static void Initialize()
    {
        IsBGM = BgmPrefs;
        SoundManager.Instance.SetBGMVolume(IsBGM ? 1f : 0.001f);
        IsSFX = SfxPrefs;
        SoundManager.Instance.SetSFXVolume(IsSFX ? 1f : 0.001f);
        IsVibrate = VibratePrefs;
        IsAlarm = AlarmPrefs;
        IsHint = HintPrefs;
    }
    
    //설정
    public static bool IsBGM;
    public static bool IsSFX;
    public static bool IsVibrate;
    public static bool IsAlarm;
    public static bool IsHint;

    public static bool BgmPrefs
    {
        get => PlayerPrefs.GetInt("BGM", 1) == 1;
        set
        {
            PlayerPrefs.SetInt("BGM", value ? 1 : 0);
            
            SoundManager.Instance.SetBGMVolume(IsBGM ? 1f : 0.001f);
            IsBGM = value;
        }
    }

    public static bool SfxPrefs
    {
        get => PlayerPrefs.GetInt("SFX", 1) == 1;
        set
        {
            PlayerPrefs.SetInt("SFX", value ? 1 : 0);
            SoundManager.Instance.SetSFXVolume(IsSFX ? 1f : 0.001f);
            IsSFX = value;
        }
    }

    public static bool VibratePrefs
    {
        get => PlayerPrefs.GetInt("VIBRATE", 1) == 1;
        set
        {
            PlayerPrefs.SetInt("VIBRATE", value ? 1 : 0);
            IsVibrate = value;
        }
    }

    public static bool AlarmPrefs
    {
        get => PlayerPrefs.GetInt("ALARM", 1) == 1;
        set
        {
            PlayerPrefs.SetInt("ALARM", value ? 1 : 0);
            IsAlarm = value;
        }
    }

    public static bool HintPrefs
    {
        get => PlayerPrefs.GetInt("INGAME_HINT", 1) == 1;
        set
        {
            PlayerPrefs.SetInt("INGAME_HINT", value ? 1 : 0);
            IsHint = value;
        }
    }
}

[RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupSetting)]
public class PopupSetting : UILayer
{
    [SerializeField] private BMButton btnBGM;
    [SerializeField] private BMButton btnSFX;
    [SerializeField] private BMButton btnVibrate;
    [SerializeField] private BMButton btnAlarm;
    [SerializeField] private BMButton btnHint;
    [SerializeField] private BMButton btnHelp;
    [SerializeField] private BMButton btnPrivacy;
    [SerializeField] private BMButton btnDelete;

    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        UpdateView();
    }

    public void OnClickBGM()
    {
        SettingOptions.BgmPrefs = !SettingOptions.BgmPrefs;
        SoundManager.Instance.SetBGMVolume(SettingOptions.IsBGM ? 1f : 0.001f);
        UpdateView();
    }

    public void OnClickSFX()
    {
        SettingOptions.SfxPrefs = !SettingOptions.SfxPrefs;
        SoundManager.Instance.SetSFXVolume(SettingOptions.IsSFX ? 1f : 0.001f);
        UpdateView();
    }

    public void OnClickVibrate()
    {
        SettingOptions.VibratePrefs = !SettingOptions.VibratePrefs;
        UpdateView();

        SoundManager.PlayClick();
        HapticPatternsHelper.PlayHardHaptic();
    }

    public void OnClickAlarm()
    {
        SettingOptions.AlarmPrefs = !SettingOptions.AlarmPrefs;
        UpdateView();
    }

    public void OnClickHint()
    {
        SettingOptions.HintPrefs = !SettingOptions.HintPrefs;
        UpdateView();
    }

    public void OnClickHelp()
    {
        Application.OpenURL($"mailto:{SpecOptionDict.SupportEmail}?subject=&body=");
    }

    public void OnClickPrivacy()
    {
        Application.OpenURL("https://www.cookapps.com/tos-n-pp?start=0");
    }

    public void OnClickChangeNickName()
    {
        SceneUILayerManager.Instance.PushUILayerAsync<PopupChangeName>().Forget();
    }

    public void OnClickDelete()
    {
        SceneUILayerManager.Instance.PushUILayerAsync<PopupDeleteAccount>().Forget();
    }

    private void UpdateView()
    {
        //컨디션 체크
        btnBGM.SetClickableState(SettingOptions.IsBGM);
        btnSFX.SetClickableState(SettingOptions.IsSFX);
        btnVibrate.SetClickableState(SettingOptions.IsVibrate);
        btnAlarm.SetClickableState(SettingOptions.IsAlarm);
        btnHint.SetClickableState(SettingOptions.IsHint);

        // txtUID.text = string.Empty;// $"UID : {.Uid}";

        //페북, 인스타 좋아요
        // goFacebookLike.SetActive(!PDManager.Data.Info.IsFacebookLike);
        // goInstagramFollow.SetActive(!PDManager.Data.Info.IsInstagramFollow);
        // txtFacebookReward.text = $"+{ShopManager.Inst.GetReward("LOBBY_FACEBOOK_LIKE")[0].amount}";
        // txtInstagramReward.text = $"+{ShopManager.Inst.GetReward("LOBBY_INSTAGRAM_FOLLOW")[0].amount}";
    }
}
