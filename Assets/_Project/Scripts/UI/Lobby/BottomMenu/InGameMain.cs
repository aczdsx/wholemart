using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cookapps.Heroassemble.V1;
using CookApps.Playgrounds;
using CookApps.Playgrounds.UIManagements;
using CookApps.Playgrounds.Utility;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Cysharp.Text;
using DG.Tweening;
using GrpcTown;
using Tech.Universal.V2;
using TMPro;
using UnityEngine.Pool;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class InGameMain : UILayer
{
    protected static InGameMain instance;
    private CameraManager cameraManager;
    public CameraManager GetCameraManager() => cameraManager;

    public static bool isAssemble = false;

    [SerializeField] private QuestPanelContainer questPanelContainer;
    [SerializeField] private StageInfoNode stageInfoNode;
    [SerializeField] private IngameRecountPanel recountPanel;

    protected InGameState inGameState;

    public static GameMode CurrentGameMode { get; private set; } = GameMode.None;
    public static event Action<GameMode> OnGameModeChanged;

    public void ShowRecountPanel(bool isOn) => recountPanel.CachedGo.SetActive(isOn);

    [SerializeField] private TowerLobbyTopNode towerTopNode;

    public StageInfoNode GetStageInfoNode()
    {
        return stageInfoNode;
    }

    [SerializeField] private TowerInGameTopNode towerInGameTopNode;

    public TowerInGameTopNode GetTowerInGameTopNode()
    {
        return towerInGameTopNode;
    }

    public IconNode GetIconInfoNode()
    {
        return InGameBase.GetIngameBaseUI().GetIconNode();
    }

    [SerializeField] private SkillNode skillNode;
    public SkillNode GetSkillNode() => skillNode;

    [SerializeField] private GuildTopNode guildTopNode;
    public GuildTopNode GetGuildTopNode() => guildTopNode;

    [SerializeField] private MainPanelHolder[] holders;
    [SerializeField] private MainBottomButton[] bottomButtons;
    [SerializeField] private RectTransform bottomCloseNode;
    private int[] iconLeftTweenValue = { 10, -250 };
    private int[] iconRightTweenValue = { -10, 250 };
    private Tweener[] iconTweeners = new Tweener[2];

    public MainPanelHolder GetPanelHolder(int index)
    {
        return holders[index];
    }

    private int openedPanelIndex = -1;
    public bool IsTabAnimating { get; private set; } = false;
    private bool isTabOpen = false;

    [SerializeField] private TextMeshProUGUI txtAuto;
    [SerializeField] private GameObject objAutoEffect;
    [SerializeField] private TextMeshProUGUI txtAssembleAuto;
    [SerializeField] private GameObject objAutoAssembleEffect;

    [SerializeField] private VillageBanner villageBanner;
    // public VillageBanner GetVillageBanner() => villageBanner;

    [SerializeField] private GuildBanner guildBanner;
    // public GuildBanner GetGuildBanner() => guildBanner;

    [SerializeField] private TowerOfProofBanner towerOfProofBanner;
    
    public void RefreshAssembleAutoUI(bool isAuto)
    {
        objAutoAssembleEffect.SetActive(isAuto);
    }

    private LobbyEnterFlowRunner enterFlowRunner;
    private bool isEnterFlowRunning;

    private int midasPackageFailCount;
    public static event Action<int> OnOpenMainUI;

    public void RefreshAutoUI(bool isAuto)
    {
        objAutoEffect.SetActive(isAuto);
    }

    // public bool isDungeon;
    public DungeonType dungeonType;

    private int characterCnt = 0;

    public int GetAssembleCharacterCnt()
    {
        return characterCnt;
    }

    public void ResetAssembleCnt()
    {
        characterCnt = 0;
    }

    public void IncAssembleCnt()
    {
        characterCnt = IngameObjectManager.Instance.GetAllHeroCount();
    }

    [SerializeField] private Image imgAssemble;
    [SerializeField] private Sprite[] sprAssemble;

    [SerializeField] private GameObject fxBossSceneChange;

    public async UniTask BossAnim(string animName)
    {
        var anim = fxBossSceneChange.GetComponent<Animator>();

        if (animName == "FX_Scene_Change")
        {
            fxBossSceneChange.SetActive(true);
            anim.Rebind();
        }

        anim.Play(animName);

        if (animName == "FX_Scene_Change_End")
        {
            await UniTask.Delay(1500);
            fxBossSceneChange.SetActive(false);
        }
    }



    [SerializeField] private Transform trMouseEffectParent;

    public Transform TrMouseEffectParent()
    {
        return trMouseEffectParent;
    }

    public static CancellationToken GetCancellationToken()
    {
        return instance == null ? CancellationToken.None : instance.destroyCancellationToken;
    }

    public static InGameMain GetIngameMainUI()
    {
        return instance;
    }

    [Header("Assemble")] 
    [SerializeField] private AssembleBanner assembleBanner;
    [SerializeField] private SimpleImageColorSwapper simpleImageColorSwapper;
    [SerializeField] private SimpleImageColorSwapper simpleImageColorDecoSwapper;
    [SerializeField] private SimpleParticleColorSwapper assembleParticleSystem;
    [SerializeField] private SimpleParticleColorSwapper assembleOutlineParticleSystem;
    private float maxAssemble = 10;
    private float currentAssemble = 0;

    public float GetCurrentAssemble()
    {
        return currentAssemble;
    }

    public void ChangeAssemble(int value)
    {
        currentAssemble = value;
    }

    private float maxAssembleTimer = 5;
    private float assembleTimer;
    [SerializeField] private Image fillAssemble;
    [SerializeField] private Button btnAssemble;

    private bool isAssembleUseOn = false;
    [SerializeField] private GameObject assembleUI;
    [SerializeField] private GameObject assembleEffect;
    private List<IngameEffectWithParticleBase> fxAssembleLoop = new List<IngameEffectWithParticleBase>();
    private List<FX_Assemble_Loop2> fxAssembleLoop2 = new List<FX_Assemble_Loop2>();
    [Header("SpeedUp")] [SerializeField] private TextMeshProUGUI txtTimer;
    [SerializeField] private GameObject objSpeedUpIcon;
    [SerializeField] private GameObject objSpeedUpEffect;
    [SerializeField] private TextMeshProUGUI txtSpeedUpOnOff;
    [SerializeField] private TextMeshProUGUI txtSpeedRamainCount;
    private float assembleGravityPower;
    private float debuffAttackPowerRate;

    [SerializeField] public Transform trTownUi;
    [SerializeField] private SimpleImageSwapper simpleTownImageSwapper;
    [SerializeField] private TextMeshProUGUI txtBtnTown;
    [SerializeField] private TextMeshProUGUI txtBtnGuild;
    private UserVillageBuild statueData;

    [SerializeField] private GameObject[] HideTowerStage;
    public bool isTestSpeech = false;
    private float townTimer;

    
    public override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        instance = this;
        SetGameMode(GameMode.Stage);
        inGameState = GameStateManager.Instance.GetPlayerState<InGameState>();
        UserDataManager.Instance.AddTicketBadge();
        AppLifeCycleEventsDispatcher.OnPause += OnHideApp;

        checkVersionExpireTimestamp =
            ServerTime.GetServerTime().AddSeconds(SpecOptionDict.VersionCheckTime).ToIntTimestamp();

        Initialize();
        SetAutoSkill();
        SetAutoAssemble();
        TopUI.AddToUI(this, false, true, true, true, false);
        bottomCloseNode.gameObject.SetActive(false);

        isTabOpen = false;
        IsTabAnimating = false;
        cameraManager = GameObject.Find("CameraManager").GetComponent<CameraManager>();
        IngameManager.Instance.StartIngame();
        assembleBanner.Init();
        holders[0].OnPanelLoaded += panel => skillNode.SetFollowable(panel as TrainingPanel);
        holders[0].OnPanelUnloaded += panel => skillNode.ClearFollowable();

        for (var i = 0; i < holders.Length; i++)
        {
            holders[i].Initialize();
        }

        //UserDataManager.Instance.SetGuideQuestLevel(800);
        questPanelContainer.RefreshPanels();
        InGameBase.GetIngameBaseUI().GetIconNode().InitAdTimer();
        LocalUserDataManager.Instance.LoadData();
        UserDataManager.onActionBuySeasonPassSetAutoSpeedUp += RefreshAutoSpeedUi;
        InitSpeedUp();

        // var banner1 = FindObjectOfType<DailyRewardBanner>();
        // if (banner1 != null)
        //     banner1.ActiveDailyIcon();
        // var banner2 = FindObjectOfType<RollBookRewardBanner>();
        // if (banner2 != null)
        //     banner2.ActiveRollBookIcon();

        UserDataManager.OnCurrentGuideQuestUpdated += UnlockContents;
        UserDataManager.OnCurrentGuideQuestUpdated += IsCheckUnlockBuild;

        UnlockContents();
        RunEnterFlow();
        InGameBase.GetIngameBaseUI().GetIconNode().InitIcon();
        
        statueData = UserDataManager.Instance.GetUserVillageBuildData(BuildingType.Common);
        var spec = SpecDataManager.Instance.GetStatusSpec(statueData.BuildGrade + 1);
        var name = (SimpleSwapType)Enum.Parse(typeof(SimpleSwapType), "Statue_" + (spec.acq_type + 1));
        assembleParticleSystem.Swap(name);
        assembleOutlineParticleSystem.Swap(name);
        InitBuildLock();
        IsCheckUnlockBuild();
        txtBtnTown.text = LocalizationCache.Get("Return_Village");

        recountPanel.CachedGo.SetActive(
            UserDataManager.Instance.GetLastStageId() >= SpecOptionDict.DealMeterUnlockStage);
        GetStageInfoNode().InitSetWaveUI();

        InitStatue();

        UserDataManager.OnTowerSeasonEndEvent += OnTowerSeasonEnd;
        PostMonitor.StartMonitoring();

        var settingState = GameStateManager.Instance.GetGlobalState<GameSettingState>();
        FPS.Change_Fps(settingState.IsFps);
        
        IngameMainFlowManager.Instance.AddUpdateListener(0, ManagedUpdate);
        StartCoroutine(CheckRedDot());
        StartCoroutine(CheckVersion());
    }

    protected override void Awake()
    {
        base.Awake();
        UserBadgeData();
    }

    private void CheckLockMoveMapBanner()
    {
        switch (CurrentGameMode)
        {
            case GameMode.Dungeon:
                villageBanner.RefreshUI(true);
                guildBanner.RefreshUI(true);
                towerOfProofBanner.RefreshUI(true);
                break;
        }
    }

    public void CheckMoveMapBannerUnlock()
    {
        var currentGuideQuestLevel = UserDataManager.Instance.GetGuideQuestLevel();
        villageBanner.gameObject.SetActive(currentGuideQuestLevel >= SpecOptionDict.VillageUnlock);
        guildBanner.gameObject.SetActive(currentGuideQuestLevel >= SpecOptionDict.GuildUnlock);
        towerOfProofBanner.gameObject.SetActive(currentGuideQuestLevel >= SpecOptionDict.TowerOfProofUnlock);
        if (currentGuideQuestLevel >= SpecOptionDict.VillageUnlock)
            villageBanner.RefreshUI(false);
        if (currentGuideQuestLevel >= SpecOptionDict.GuildUnlock)
            guildBanner.RefreshUI(false);
        if (currentGuideQuestLevel >= SpecOptionDict.TowerOfProofUnlock)
            towerOfProofBanner.RefreshUI(false);
    }
    
    public void CheckMoveMapBannerVillage(bool active)
    {
        var currentGuideQuestLevel = UserDataManager.Instance.GetGuideQuestLevel();
        villageBanner.gameObject.SetActive(currentGuideQuestLevel >= SpecOptionDict.VillageUnlock && active);
    }
    
    public void CheckMoveMapBannerGuild(bool active)
    {
        var currentGuideQuestLevel = UserDataManager.Instance.GetGuideQuestLevel();
        guildBanner.gameObject.SetActive(currentGuideQuestLevel >= SpecOptionDict.GuildUnlock && active);
    }
    
    public void CheckMoveMapBannerTower(bool active)
    {
        var currentGuideQuestLevel = UserDataManager.Instance.GetGuideQuestLevel();
        towerOfProofBanner.gameObject.SetActive(currentGuideQuestLevel >= SpecOptionDict.TowerOfProofUnlock && active);
    }
    
    private void UserBadgeData()
    {
        UserDataManager.Instance.RefreshAllBeginnerQuestsBadge();
        UserDataManager.Instance.InitPhotoRedDot();
    }

    private void InitStatue()
    {
        var spceStatue = SpecDataManager.Instance.GetAllStatusSpec();

        foreach (var spec in spceStatue)
        {
            var assembleStone = IngameEffectFactory.Get("FX_Stone_Statue_" + (spec.id)) as FX_Stone_Statue;

            if (assembleStone == null)
                continue;

            assembleStone.Initialize(Vector2.one * 10000, false);
            //assembleStone.transform.position = Vector2.one * 10000;
            assembleStone.Remove();
        }

    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        UserDataManager.OnCurrentGuideQuestUpdated -= UnlockContents;
        UserDataManager.OnCurrentGuideQuestUpdated -= IsCheckUnlockBuild;
        UserDataManager.onActionBuySeasonPassSetAutoSpeedUp -= RefreshAutoSpeedUi;
    }

    private void UnlockContents()
    {
        if (CurrentGameMode == GameMode.Pvp || CurrentGameMode == GameMode.TowerOfProofStage ||
            CurrentGameMode == GameMode.Conquest)
            return;

        bottomButtons[2].SetLock(UserDataManager.Instance.GetGuideQuestLevel() < SpecOptionDict.SummonUnlockGuideLevel);

        bottomButtons[3].SetLock(UserDataManager.Instance.GetGuideQuestLevel() < SpecOptionDict.DungeonUnlock);

        bottomButtons[4].SetLock(UserDataManager.Instance.GetGuideQuestLevel() < SpecOptionDict.PvpUnlock ||
                                 SpecOptionDict.PvpOn == 0);

        bottomButtons[5].SetLock(UserDataManager.Instance.GetGuideQuestLevel() < SpecOptionDict.ShopTabUnlock);
        CheckShopButton();

        skillNode.Refresh();

        recountPanel.CachedGo.SetActive(UserDataManager.Instance.GetGuideQuestLevel() >=
                                        SpecOptionDict.DealMeterUnlockStage);
    }

    private void CheckShopButton()
    {
        var state = GameStateManager.Instance.GetGlobalState<HortorClientOptionState>();
        bottomButtons[5].gameObject.SetActive(!state.IsReviewMode);
    }

    public override void OnPostExit()
    {
        base.OnPostExit();
        IngameMainFlowManager.Instance.RemoveUpdateListener(ManagedUpdate);
        instance = null;
        enterFlowRunner?.Clear();
        PostMonitor.StopMonitoring();
        AppLifeCycleEventsDispatcher.OnPause -= OnHideApp;
        // CurrentGameMode = GameMode.None;
        UserDataManager.OnTowerSeasonEndEvent -= OnTowerSeasonEnd;
    }

    public override void OnBackButton(ref bool offPrevUI)
    {
        offPrevUI = OnQuitMainPanel();

        if (offPrevUI == false)
        {
            OnClickQuit();
        }
    }

    public void OnClickQuit()
    {
        SceneUIManager.Instance.RequestPushUI("Popup_GameQuit");
    }



    public bool IsTabOpen()
    {
        return isTabOpen;
    }

    public int OpenTabIndex()
    {
        return openedPanelIndex;
    }

    private bool OnQuitMainPanel()
    {
        if (isTabOpen == true)
        {
            OnClickBottomMenu(OpenTabIndex());
            return true;
        }

        return false;
    }


    public void PvpMenu(int idx)
    {
        holders[4].SetOnPanelLoadedOneTime(panel => panel.GetComponent<ArenaPanel>().SetCurrentIdx(idx));
    }

    //private bool isOpenPaenl = false;


    public void OnClickBottomMenu(int btnIdx)
    {
        if (btnIdx == -1)
            btnIdx = openedPanelIndex;

        if (holders[btnIdx].IsBusy)
        {
            return;
        }

        if (openedPanelIndex == btnIdx)
            return;

        if (openedPanelIndex != -1)
        {
            bottomButtons[openedPanelIndex].SetActiveIcon(true);
            holders[openedPanelIndex].Close().Forget();
        }

        isTabOpen = true;
        openedPanelIndex = btnIdx;
        IsTabAnimating = true;
        var pos = bottomCloseNode.position;
        pos.x = bottomButtons[btnIdx].CachedRectTr.position.x;
        bottomCloseNode.position = pos;
        bottomCloseNode.gameObject.SetActive(true);
        bottomButtons[btnIdx].SetActiveIcon(false);
        holders[btnIdx].Open().ContinueWith(() =>
        {
            //isOpenPaenl = false;
            IsTabAnimating = false;
            OnOpenMainUI?.Invoke(btnIdx);
        }).Forget();
    }

    public void IconTabTween(bool isOn)
    {
        if (isOn == true)
        {
            foreach (var tr in InGameBase.GetIngameBaseUI().GetTrIcon())
            {
                var drawers = tr.GetComponentsInChildren<DrawerBanner>();
                foreach (var drawer in drawers)
                    drawer.CloseDrawer();
            }

            iconTweeners[0] = InGameBase.GetIngameBaseUI().GetTrIcon()[0].DOAnchorPosX(iconLeftTweenValue[1], 0.2f)
                .OnComplete(() => iconTweeners[0] = null);
            iconTweeners[1] = InGameBase.GetIngameBaseUI().GetTrIcon()[1].DOAnchorPosX(iconRightTweenValue[1], 0.2f)
                .OnComplete(() => iconTweeners[1] = null);
        }
        else
        {
            iconTweeners[0] = InGameBase.GetIngameBaseUI().GetTrIcon()[0].DOAnchorPosX(iconLeftTweenValue[0], 0.2f)
                .OnComplete(() => iconTweeners[0] = null);
            iconTweeners[1] = InGameBase.GetIngameBaseUI().GetTrIcon()[1].DOAnchorPosX(iconRightTweenValue[0], 0.2f)
                .OnComplete(() => iconTweeners[1] = null);
        }
    }

    public void CloseTab()
    {
        if (openedPanelIndex != -1)
        {
            OnClickBottomMenu(openedPanelIndex);
        }
    }

    public void CloseForceTab()
    {
        if (openedPanelIndex != -1)
        {
            int idx = openedPanelIndex;
            GetCameraManager().SetVirCam(1);
            isTabOpen = false;
            openedPanelIndex = -1;
            IsTabAnimating = true;
            bottomCloseNode.gameObject.SetActive(false);
            bottomButtons[idx].SetActiveIcon(true);
            holders[idx].ForceClose().ContinueWith(() => IsTabAnimating = false).Forget();
            IconTabTween(false);
            GetIconInfoNode().OpenPackagePopup();
        }
    }

    public void OnClickRecentWave()
    {
        stageInfoNode.DisableRepeatBtn();
        UserDataManager.Instance.SetRecentStage();
        GetSkillNode().GetStageCollectGuideBanner().ShowBanner(false);
        var result = IngameMainFlowManager.Instance.AddNextState<FlowStateStageResult>();
        result.IsClearCharacter = true;
        IngameMainFlowManager.Instance.IsCombatState = false;
        result.IsAlive = true;
    }

    [SerializeField] private Color[] color;

    public void SetAutoSkill()
    {
        if (UserDataManager.Instance.GetGuideQuestLevel() < SpecOptionDict.AutoSkillOpenGuideQuestLevel)
        {
            inGameState.IsAutoSkill = false;
            txtAuto.text = LocalizationCache.Get("LobbyUI_OFF");
            txtAuto.color = color[0];
            return;
        }

        UserDataManager.Instance.UpdateQuest(QuestType.SKILL_AUTO_ON, 1);
        IngameObjectManager.Instance.ChangeAuto(inGameState.IsAutoSkill);
        var key = IngameObjectManager.Instance.IsAuto == true ? "LobbyUI_ON" : "LobbyUI_OFF";
        txtAuto.text = LocalizationCache.Get(key);
        txtAuto.color = IngameObjectManager.Instance.IsAuto == true ? color[1] : color[0];

        RefreshAutoUI(inGameState.IsAutoSkill);
        GameStateManager.Instance.SaveAll(true);
    }

    public void OnClickAuto()
    {
        if (UserDataManager.Instance.GetGuideQuestLevel() < SpecOptionDict.AutoSkillOpenGuideQuestLevel)
        {
            AlertMessageManager.Instance.ShowAlertMessage(ZString.Format(LocalizationCache.Get("TOAST_GuideQuest_Lock"),
                SpecOptionDict.AutoSkillOpenGuideQuestLevel));
            return;
        }

        inGameState.IsAutoSkill = !inGameState.IsAutoSkill;
        SetAutoSkill();
    }

    public bool GetAutoSkill()
    {
        return inGameState.IsAutoSkill;
    }

    public void SetMidasCount()
    {
        midasPackageFailCount++;
    }
    private int GetShowMidas()
    {
        return midasPackageFailCount;
    }

    public void OpenMidasPackage()
    {
        bool isPurchase = UserDataManager.Instance.IsPurchasedStagePackage(1000004);
        if (GetShowMidas() >= 2 && isPurchase == false)
        {
            SceneUIManager.Instance.RequestPushUI("Popup_Prd_StageClearPackage");
            midasPackageFailCount = 0;
        }
    }

    public void ResetDungeon()
    {
        stageInfoNode.ResetBtn();
        dungeonType = DungeonType.None;
        SetGameMode(GameMode.Stage);
    }

    private void OnHideApp()
    {
        OnApplicationPause(true);
    }

    void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            InGameBase.GetIngameBaseUI().GetIconNode().SaveAdData();
        }
    }

    void OnApplicationQuit()
    {
        InGameBase.GetIngameBaseUI().GetIconNode().SaveAdData();
    }

    #region Speed

    public void InitSpeedUp()
    {
        if (UserDataManager.Instance.GetGuideQuestLevel() < SpecOptionDict.SpeedUpOpenGuideQuestLevel)
        {
            if (UserDataManager.Instance.IsSeasonPassPremiumOpened())
            {
                RefreshAutoSpeedUi(false);
            }
            else
            {
                ActiveSpeedUI(false);
            }

            return;
        }

        if (UserDataManager.Instance.IsSeasonPassPremiumOpened())
        {
            var isAuto = UserDataManager.Instance.IsAutoSpeedUp();
            RefreshAutoSpeedUi(isAuto);
            return;
        }

        UserDataManager.Instance.SaveAutoSpeedUp(false);

        string txtSpeed = "LobbyUI_ON";

        if (UserDataManager.Instance.GetSpeedUpRemainTime() <= 0)
        {
            OnClickSpeed(false);
        }
        else
        {
            objSpeedUpEffect.SetActive(true);
            txtTimer.gameObject.SetActive(true);
            // objSpeedUpIcon.gameObject.SetActive(false);
            txtSpeedUpOnOff.gameObject.SetActive(false);
            IngameMainFlowManager.Instance.SetPlaySpeed(SpecOptionDict.X2actualSpeedScale);
            txtSpeedUpOnOff.text = LocalizationCache.Get(txtSpeed);
            txtSpeedRamainCount.gameObject.SetActive(false);
        }


    }

    private void RefreshAutoSpeedUi(bool isAuto)
    {
        if (UserDataManager.Instance.IsSeasonPassPremiumOpened())
        {
            txtTimer.gameObject.SetActive(false);
            // objSpeedUpIcon.gameObject.SetActive(false);
            txtSpeedUpOnOff.gameObject.SetActive(true);
            txtSpeedRamainCount.gameObject.SetActive(false);
            objSpeedUpEffect.SetActive(isAuto);
            var txtAuto = isAuto == true ? "LobbyUI_ON" : "LobbyUI_OFF";
            txtSpeedUpOnOff.text = LocalizationCache.Get(txtAuto);
            txtSpeedUpOnOff.color = isAuto == true ? color[1] : color[0];
            var speed = isAuto == true ? SpecOptionDict.X2actualSpeedScale : 1;
            IngameMainFlowManager.Instance.SetPlaySpeed(speed);
        }
        else
        {
            ActiveSpeedUI(isAuto);
        }
    }

    private void ActiveSpeedUI(bool isOn)
    {
        var speed = isOn == true ? SpecOptionDict.X2actualSpeedScale : 1;

        if (isOn == true)
        {
            objSpeedUpEffect.SetActive(true);
            txtTimer.gameObject.SetActive(true);
            //      objSpeedUpIcon.gameObject.SetActive(false);
            txtSpeedUpOnOff.gameObject.SetActive(false);
            txtSpeedRamainCount.gameObject.SetActive(false);
        }
        else
        {
            objSpeedUpEffect.SetActive(false);
            txtSpeedUpOnOff.gameObject.SetActive(false);
            txtTimer.gameObject.SetActive(false);
            //     objSpeedUpIcon.gameObject.SetActive(true);
            txtSpeedRamainCount.gameObject.SetActive(true);
            txtSpeedRamainCount.text =
                (SpecOptionDict.SpeedUpMaxCount - UserDataManager.Instance.GetSpeedUpActiveCount()) + "/" +
                SpecOptionDict.SpeedUpMaxCount;
        }

        IngameMainFlowManager.Instance.SetPlaySpeed(speed);
    }

    public void OnClickSpeed(bool isOn)
    {
        if (UserDataManager.Instance.IsSeasonPassPremiumOpened())
        {
            var isAuto = UserDataManager.Instance.IsAutoSpeedUp();

            UserDataManager.Instance.SaveAutoSpeedUp(!isAuto);
            RefreshAutoSpeedUi(!isAuto);
            return;
        }

        if (isOn == false)
        {
            ActiveSpeedUI(false);
            return;
        }

        if (UserDataManager.Instance.IsActiveSpeedUp() == false)
        {
            OpenWatchAdsPopup(null);
            return;
        }

        if (UserDataManager.Instance.GetSpeedUpRemainTime() > 0)
            return;

        if (UserDataManager.Instance.GetGuideQuestLevel() < SpecOptionDict.SpeedUpOpenGuideQuestLevel)
        {
            AlertMessageManager.Instance.ShowAlertMessage(ZString.Format(LocalizationCache.Get("TOAST_GuideQuest_Lock"),
                SpecOptionDict.SpeedUpOpenGuideQuestLevel));
            return;
        }

        OpenWatchAdsPopup(OnClickActionSpeedUp);

    }


    private void OpenWatchAdsPopup(Action<bool> onAction)
    {
        Action<bool> onActionEvent = onAction;

        object[] args =
        {
            onActionEvent,
        };


        SceneUIManager.Instance.RequestPushUI("Popup_WatchAds_2x", args);
    }

    private void OnClickActionSpeedUp(bool isOn)
    {
        if (UserDataManager.Instance.GetGuideQuestLevel() < SpecOptionDict.SpeedUpOpenGuideQuestLevel)
        {
            return;
        }

        if (isOn == true)
        {
            if (UserDataManager.Instance.GetSpeedUpRemainTime() > 0)
                return;
        }

        if (isOn == true)
        {
            if (LocalUserDataManager.Instance.GetRemoveAd() == true)
            {
                if (UserDataManager.Instance.IsActiveSpeedUp() == true)
                {
                    UserDataManager.Instance.ActiveSpeedUp();
                    UserDataManager.Instance.UpdateQuest(QuestType.Speed_2X_ON, 1);
                    ActiveSpeedUI(true);
                }

            }
            else
            {
                AdNetworkManager.Instance.ShowRewardAVIAd("InGame", isSuccess =>
                {
                    if (!isSuccess)
                        return;

                    AppEventManager.SendAppEventAdReward("InGame", "2XSpeed", 1);

                    if (UserDataManager.Instance.IsActiveSpeedUp() == true)
                    {
                        UserDataManager.Instance.ActiveSpeedUp();
                        UserDataManager.Instance.UpdateQuest(QuestType.Speed_2X_ON, 1);
                        ActiveSpeedUI(true);
                    }
                });
            }
        }
        else
        {
            ActiveSpeedUI(false);
        }
    }


    private float elapsedTime;


    private void CalculateSpeedUp()
    {
        if (UserDataManager.Instance.GetSpeedUpRemainTime() <= 0)
            return;

        if (UserDataManager.Instance.IsSeasonPassPremiumOpened())
        {
            return;
        }

        if (UserDataManager.Instance.CalculateSpeedUpRemainTime())
        {
            OnClickSpeed(false);
        }
    }

    private void ManagedUpdate(float dt)
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.K))
        {
            UserDataManager.Instance.AddHardCurrency(HardCurrencyLocation.GeneralReward, 6);
            //UserDataManager.Instance.GetRewardTowerSweep(5);
            //UserDataManager.Instance.AddTowerSelectBuff(2);
        }
        else if (Input.GetKeyDown(KeyCode.P))
        {
            UserDataManager.Instance.AddTowerSelectBuff(14);
        }
        else if (Input.GetKeyDown(KeyCode.RightBracket))
        {
            OnTowerSeasonEnd(null);
        }
#endif
        if (CurrentGameMode == GameMode.Town)
        {
            townTimer += Time.deltaTime;
        }

        CalculateSpeedUp();

        InGameBase.GetIngameBaseUI().GetIconNode().SaveAdBuffTimer();
        var reduceTimer = UserDataManager.Instance.GetSpeedUpRemainTime();
        txtTimer.text = GameUtils.SetLocalizedMinuteTimeFormat((long)reduceTimer);

        var ingameMainUI = GetIngameMainUI();
        if (ingameMainUI != null)
        {
            var iconInfoNode = GetIconInfoNode();
            if (iconInfoNode != null)
            {
                iconInfoNode.OfflineTimer(Time.deltaTime);
            }
            else
            {
                Debug.LogError("iconInfoNode ????");
            }
        }
        else
        {
            Debug.LogError("ingameMainUI ????");
        }

        if (Input.GetMouseButtonDown(0))
        {
            elapsedTime = 0;
            CreateTouchEffect();
        }

        if (SleepModeManager.Instance.IsShowing)
            return;
        elapsedTime += Time.unscaledDeltaTime;
        if (SpecOptionDict.SleepModeTimer < elapsedTime)
        {
            SleepModeManager.Instance.Show();
        }

        if (IngameMainFlowManager.Instance.IsPaused)
        {
            if (iconTweeners[0] != null)
                iconTweeners[0].ManualUpdate(Time.deltaTime, Time.deltaTime);
            if (iconTweeners[1] != null)
                iconTweeners[1].ManualUpdate(Time.deltaTime, Time.deltaTime);
        }
    }

    private int checkVersionExpireTimestamp;

    private IEnumerator CheckVersion()
    {
        while (true)
        {
            while (ServerTime.GetServerTime().ToIntTimestamp() < checkVersionExpireTimestamp)
                yield return null;

            UserDataManager.Instance.SaveVillageOfflineRewardTime();

            var task = GrpcGame.GameGrpcManager.Instance.CheckVersion();
            var awaiter = task.GetAwaiter();
            while (!awaiter.IsCompleted)
                yield return null;
            
            checkVersionExpireTimestamp = ServerTime.GetServerTime().AddSeconds(SpecOptionDict.VersionCheckTime).ToIntTimestamp();
            if (task.Status != UniTaskStatus.Succeeded)
                continue;
            
            var response = awaiter.GetResult();
            if (response.IsError)
                continue;

            if (response.CheckUpdateStatus != CheckVersionResponse.Types.UpdateStatus.Needless)
            {
                checkVersionExpireTimestamp = ServerTime.GetServerTime().AddDays(1).ToIntTimestamp();
                if (response.CheckUpdateStatus != CheckVersionResponse.Types.UpdateStatus.Optional)
                {
                    UserDataManager.Instance.SaveImmediately(false);
                    IngameMainFlowManager.Instance.Pause();
                }
            }
        }
    }

    private int checkRedDotExpireTimestamp;

    private IEnumerator CheckRedDot()
    {
        while (true)
        {
            while (ServerTime.GetServerTime().ToIntTimestamp() < checkRedDotExpireTimestamp)
                yield return null;

            UserDataManager.Instance.SaveVillageOfflineRewardTime();
            var task = GrpcGame.GameGrpcManager.Instance.CheckRedDot(CurrentGameMode == GameMode.Town ? 2 : 1);
            var awaiter = task.GetAwaiter();
            while (!awaiter.IsCompleted)
                yield return null;
            
            checkRedDotExpireTimestamp = ServerTime.GetServerTime().AddSeconds(SpecOptionDict.RedDotCheckTime).ToIntTimestamp();
            if (task.Status != UniTaskStatus.Succeeded)
                continue;
                        
            var response = task.GetAwaiter().GetResult();
            if (response.IsError)
                continue;

            if (UserDataManager.Instance.NoteLastId < response.ReddotInfo.NoteLastId)
            {
                UserDataManager.Instance.NoteLastId = response.ReddotInfo.NoteLastId;
                BadgeManager.Instance.AddBadge(BadgeType.RedDot, "Note/New");
            }
            
            if (ConquestManager.Instance.LastConquestBribeId < response.ReddotInfo.ConquestRewardLastId)
            {
                ConquestManager.Instance.SetLastConquestBribeId(response.ReddotInfo.ConquestRewardLastId);
                BadgeManager.Instance.AddBadge(BadgeType.RedDot, "ConquestBribe/New");
            }
        }
    }

    private void CreateTouchEffect()
    {
        var effect = IngameEffectFactory.Get("FX_Touch", InGameMain.GetIngameMainUI().TrMouseEffectParent());
        var mPos = CookApps.Playgrounds.UIManagements.CameraManager.Main.ScreenToWorldPoint(Input.mousePosition);
        var pos = RectTransformUtility.WorldToScreenPoint(CookApps.Playgrounds.UIManagements.CameraManager.Main, mPos);
        effect.Initialize(pos, false);
        effect.transform.position = pos;
    }

    #endregion

    #region GameMode

    public static void SetGameMode(GameMode mode)
    {
        CurrentGameMode = mode;
        if (!instance)
            return;

        OnGameModeChanged?.Invoke(mode);
        instance.CheckLockMoveMapBanner();
    }

    #endregion

    #region Assemble

    public void Initialize()
    {
        maxAssemble = SpecOptionDict.AssembleMaxGauge;
        maxAssembleTimer = SpecOptionDict.AssembleTime;
    }

    public void OnClickAssemble()
    {
        if (UserDataManager.Instance.GetLastStageId() < SpecOptionDict.AssembleBtnUnlock)
        {
            return;
        }

        if (CurrentGameMode == GameMode.Pvp || CurrentGameMode == GameMode.Conquest)
            return;

        isAssemble = !isAssemble;

        if (isAssemble == true)
        {
            _ = AssembleUI(true);
        }
        else
        {
            //cameraManager.AssembleCameraSet(false);
            foreach (var target in IngameObjectManager.Instance.GetCharacterAll())
            {
                target.IsAssemble = false;
                target.IsInvincibility = false;
                target.GetCharacterView().InitCnt();
                target.GetCharacterView().SizeDown();

                if (target.IsAlive == false)
                {

                    continue;
                }

                target.AddNextState<CharacterStateIdle>();
            }
        }
    }

    public void SetAutoAssemble()
    {
        if (UserDataManager.Instance.GetLastStageId() < SpecOptionDict.AssembleAutoUnlock)
        {
            inGameState.IsAutoAssemble = false;
            txtAssembleAuto.text = LocalizationCache.Get("LobbyUI_OFF");
            txtAssembleAuto.color = color[0];
            return;
        }

        IngameObjectManager.Instance.ChangeAutoAssemble(inGameState.IsAutoAssemble);
        var key = IngameObjectManager.Instance.IsAutoAssemble == true ? "LobbyUI_ON" : "LobbyUI_OFF";
        txtAssembleAuto.text = LocalizationCache.Get(key);
        txtAssembleAuto.color = IngameObjectManager.Instance.IsAutoAssemble == true ? color[1] : color[0];

        RefreshAssembleAutoUI(inGameState.IsAutoAssemble);
        GameStateManager.Instance.SaveAll(true);
    }

    public void OnClickAutoAssemble()
    {
        var stageId = SpecOptionDict.AssembleBtnUnlock;
        if (UserDataManager.Instance.GetLastStageId() < stageId)
        {
            if (stageId > 0)
                stageId--;
            var specStage = SpecDataManager.Instance.GetStageSpecId(stageId);
            AlertMessageManager.Instance.ShowAlertMessage(ZString.Format(LocalizationCache.Get("TOAST_Stage_Lock"),
                specStage.stage_name));
            return;
        }

        inGameState.IsAutoAssemble = !inGameState.IsAutoAssemble;
        //    OnClickDungeon(2);

        SetAutoAssemble();
    }




    public float GetTranscendValue(CharacterController controller, HeroEffect heroEffect)
    {
        if (controller == null)
            return 0;

        if (controller.GetHeroId() != IngameObjectManager.Instance.GetMainHeroId())
        {
            return 0;
        }

        var transcendIncrement = 0;
        var transcend = UserDataManager.Instance.GetUserHeroTranscends(controller.GetCharacterStat().heroId);

        if (transcend.Count == 0)
            return 0;

        foreach (var value in transcend)
        {
            var spec = SpecDataManager.Instance.GetSpecTranscendData(value.Id);

            if (spec.hero_effect == heroEffect)
            {
                return (int)spec.val_0;
            }
        }

        return 0;
    }

    public void SetAssembleFillAmount(float value, bool isUse = false, bool isForce = false)
    {
        if (UserDataManager.Instance.GetLastStageId() < SpecOptionDict.AssembleBtnUnlock)
        {
            return;
        }

        if (isForce == false)
        {
            if (InGameMain.isAssemble == true)
                return;
        }


        if (isUse == true)
            currentAssemble = 0;

        currentAssemble += value +
                           GlobalEffectCodeInfoManager.Instance.GetGameEffectCodes().CalculateAssembleGaugeGainRate();

        float inc = GetTranscendValue(IngameObjectManager.Instance.GetMainCharacter(),
            HeroEffect.LEADER_ASSEMBLE_GAGE_GAIN_RATE_UP);
        currentAssemble += currentAssemble * (inc * 0.01f);
        fillAssemble.fillAmount = (float)currentAssemble / (float)maxAssemble;

        if (currentAssemble >= maxAssemble)
        {
            float cool = GetTranscendValue(IngameObjectManager.Instance.GetMainCharacter(),
                HeroEffect.LEADER_ASSEMBLE_DURATION_RATE_UP);
            float resultMaxAssembleTimer = SpecOptionDict.AssembleTime + (SpecOptionDict.AssembleTime * (cool * 0.01f));

            assembleTimer = (resultMaxAssembleTimer) * (1f + GlobalEffectCodeInfoManager.Instance.GetGameEffectCodes()
                .CalculateAssembleDurationRate());
            maxAssembleTimer = assembleTimer;
            isAssembleUseOn = true;
            btnAssemble.interactable = true;
            assembleEffect.SetActive(true);

            statueData = UserDataManager.Instance.GetUserVillageBuildData(BuildingType.Common);
            var spec = SpecDataManager.Instance.GetStatusSpec(statueData.BuildGrade + 1);
            var name = (SimpleSwapType)Enum.Parse(typeof(SimpleSwapType), "Statue_" + (spec.acq_type + 1));
            simpleImageColorSwapper.Swap(name);
            simpleImageColorDecoSwapper.Swap(name);
            assembleParticleSystem.Swap(name);
            assembleOutlineParticleSystem.Swap(name);
            imgAssemble.sprite = sprAssemble[1];
            if (IngameObjectManager.Instance.IsAutoAssemble == true)
            {
                if (CurrentGameMode == GameMode.Pvp || CurrentGameMode == GameMode.Conquest)
                    return;

                OnClickAssemble();
            }
        }
        else
        {
            simpleImageColorSwapper.Swap(SimpleSwapType.Normal);
            simpleImageColorDecoSwapper.Swap(SimpleSwapType.Normal);
            imgAssemble.sprite = sprAssemble[0];
            btnAssemble.interactable = false;
        }
    }

    public void FullAssemble()
    {
        if (UserDataManager.Instance.GetLastStageId() < SpecOptionDict.AssembleBtnUnlock)
        {
            return;
        }

        fillAssemble.DOFillAmount(1, 0.15f).OnComplete(() =>
        {
            if (CurrentGameMode == GameMode.Town)
                return;

            currentAssemble = maxAssemble;


            float cool = GetTranscendValue(IngameObjectManager.Instance.GetMainCharacter(),
                HeroEffect.LEADER_ASSEMBLE_DURATION_RATE_UP);
            float resultMaxAssembleTimer = SpecOptionDict.AssembleTime + (SpecOptionDict.AssembleTime * (cool * 0.01f));

            assembleTimer = (resultMaxAssembleTimer) * (1f + GlobalEffectCodeInfoManager.Instance.GetGameEffectCodes()
                .CalculateAssembleDurationRate());
            maxAssembleTimer = assembleTimer;
            isAssembleUseOn = true;
            btnAssemble.interactable = true;
            assembleEffect.SetActive(true);

            var spec = SpecDataManager.Instance.GetStatusSpec(statueData.BuildGrade + 1);
            var name = (SimpleSwapType)Enum.Parse(typeof(SimpleSwapType), "Statue_" + (spec.acq_type + 1));
            simpleImageColorSwapper.Swap(name);
            simpleImageColorDecoSwapper.Swap(name);
            assembleParticleSystem.Swap(name);
            assembleOutlineParticleSystem.Swap(name);
            imgAssemble.sprite = sprAssemble[1];

            if (CurrentGameMode == GameMode.Pvp || CurrentGameMode == GameMode.Conquest)
                return;

            if (IngameObjectManager.Instance.IsAutoAssemble == true)
            {
                if (isAssemble == false)
                    OnClickAssemble();
            }
        });
    }

    public void CoolDownAssemble(float dt)
    {
        ItemAlertUpdate(dt);
        if (isAssembleUseOn == true && InGameMain.isAssemble == true)
        {
            if (btnAssemble.interactable == true)
            {
                btnAssemble.interactable = false;
            }

            assembleTimer -= dt;

            fillAssemble.fillAmount = assembleTimer / maxAssembleTimer;
            if (assembleTimer <= 0)
            {
                simpleImageColorSwapper.Swap(SimpleSwapType.Normal);
                simpleImageColorDecoSwapper.Swap(SimpleSwapType.Normal);
                imgAssemble.sprite = sprAssemble[0];
                DeactivateAssembleMode(false);
            }
        }
    }

    public void DeactivateAssembleMode(bool isForce = true, bool isRemoveEffect = false)
    {
        currentAssemble = 0;
        isAssembleUseOn = false;

        if (isRemoveEffect == true)
        {
            RemoveAssembleDebuff();
            RemoveBlackHole();
        }

        if (isAssemble == true)
            OnClickAssemble();
        _ = AssembleUI(false, true);
        SetAssembleFillAmount(0, isForce: true);


        if (IngameMainFlowManager.Instance.CurrentFlowState is FlowStateStageCombat curFlow)
        {
            if (curFlow.GetIsBoss())
            {
                if (GetIngameMainUI() != null)
                {
                    if (CurrentGameMode == GameMode.Stage)
                        AudioController.PlayMusic("BGM_Boss");
                }
            }
            else
            {
                if (GetIngameMainUI() != null)
                {
                    if (CurrentGameMode == GameMode.Stage)
                        AudioController.PlayMusic("BGM_InGame");
                }
            }
        }

        if (IngameMainFlowManager.Instance.CurrentFlowState is FlowStateStageDungeon dungeonFlow)
        {
            if (GetIngameMainUI() != null)
            {
                if (CurrentGameMode == GameMode.Dungeon)
                    AudioController.PlayMusic("BGM_Dungeon");
            }
        }

        if (IngameObjectManager.Instance.GetMainCharacter() != null)
        {
            if (IngameObjectManager.Instance.GetMainHeroId() !=
                IngameObjectManager.Instance.GetMainCharacter().GetHeroId())
            {
                InGameMain.GetIngameMainUI().GetCameraManager()
                    .ReturnMainCharacter(IngameObjectManager.Instance.GetMainHeroId());
            }
        }
    }

    public async UniTask AssembleUI(bool isOn, bool isForceRemove = false)
    {
        if (CurrentGameMode == GameMode.TowerOfProofStage)
        {
            TowerAssembleStatue(isOn);
            return;
        }


        if (isOn == true)
        {
            AudioController.Play("SFX_Assemble");

            await SpawnAssemble();

            if (IngameMainFlowManager.Instance.IsCombatState == false)
                return;

            foreach (var target in IngameObjectManager.Instance.GetCharacterAll())
            {
                if (target == null)
                    continue;
                target.GetCharacterView().IncreaseCharacterCnt();
                target.GetEffectCodeContainer().AddEffectCode(new EffectCodeInfo(80001, 0, 0), target);
                var _ = target.HP;
                target.UpdateHp();

                var spec = SpecDataManager.Instance.GetStatusSpec(statueData.BuildGrade + 1);


                var fxAssembleLoopEffect =
                    IngameEffectFactory.Get("FX_Assemble_Loop_" + (spec.acq_type + 1),
                        target.GetCharacterView().transform) as IngameEffectWithParticleBase;
                if (fxAssembleLoopEffect != null)
                {
                    fxAssembleLoopEffect.Initialize(Vector3.zero, false);

                    fxAssembleLoop.Add(fxAssembleLoopEffect);
                }

            }

            SetInvincibility();
            UserDataManager.Instance.UpdateQuest(QuestType.ASSEMBLE_USE, 1);

            if (GetIngameMainUI() != null)
            {
                if (CurrentGameMode == GameMode.Stage)
                    AudioController.PlayMusic("BGM_InGame_Assemble");
            }
        }
        else
        {
            RemoveAssemble(isForceRemove);
        }
    }

    public void RemoveAssemble(bool isForceRemove)
    {
        RemoveAssembleDebuff();
        RemoveBlackHole();
        assembleEffect.SetActive(false);
        IngameObjectManager.Instance.RemoveSummonCharacter();

        foreach (var effect in fxAssembleLoop)
        {
            if (effect != null)
                effect.Remove();
        }

        fxAssembleLoop.Clear();
        if (isForceRemove == false)
        {
            _ = RemoveAssembleEffect();
        }
        else
        {
            if (assembleStone != null)
            {
                assembleStone.Remove();
                assembleStone = null;
            }

        }

        foreach (var target in IngameObjectManager.Instance.GetCharacterAll())
        {
            var _ = target.HP;
            target.UpdateHp();
        }
    }


    public void TowerAssembleStatue(bool isOn)
    {
        if (isOn == true)
        {
            if (assembleStone != null)
            {
                assembleStone.Remove();
                assembleStone = null;
            }

            if (assembleStone == null)
            {
                assembleStone =
                    IngameEffectFactory.Get("FX_Stone_Statue_" + (statueData.BuildGrade + 1)) as FX_Stone_Statue;

                var mapData = GameObject.Find("501(Clone)");

                string mapName = mapData == null ? "502(Clone)" : "501(Clone)";
                var mapObj = GameObject.Find(mapName);
                if (mapObj == null)
                {
                    if (assembleEffect != null)
                        assembleEffect.SetActive(false);

                    if (assembleStone != null)
                    {
                        assembleStone.Remove();
                        assembleStone = null;
                    }

                    return;
                }

                MapSetting map = mapObj.transform.GetComponent<MapSetting>();

                var initPos = (Vector2)map.SetPvpPos(true, 0).position;
                
                if(assembleStone != null)
                    assembleStone.Initialize(initPos, false, 100, false, null);
            }

            if(assembleStone != null)
                assembleStone.StartAnimation();
            
            cameraManager.SetCameraShack(10, 0.2f);
        }
        else
        {
            assembleEffect.SetActive(false);
            if (assembleStone != null)
            {
                assembleStone.Remove();
                assembleStone = null;
            }
        }
    }

    private void SetInvincibility()
    {
        var gameEffectCodes = GlobalEffectCodeInfoManager.Instance.GetGameEffectCodes();
        var invincibleDuration = gameEffectCodes.CalculateAssembleInvincibleDuration();

        if (invincibleDuration == 0)
            return;

        foreach (var target in IngameObjectManager.Instance.GetCharacterAll())
        {
            target.GetEffectCodeContainer().AddOrMergeEffectCode(
                new EffectCodeInfo(100008, 0, invincibleDuration, 0, 0, 0),
                null);
        }
    }

    private FX_Stone_Statue assembleStone;

    private async UniTask RandomSpawnCharacter()
    {
        if (IngameMainFlowManager.Instance.IsCombatState == false)
            return;
        var gameEffectCodes = GlobalEffectCodeInfoManager.Instance.GetGameEffectCodes();
        var prob = gameEffectCodes.CalculateAssembleBasicRandomSummonProb() +
                   gameEffectCodes.CalculateAssembleRandomSummonProb();
        var randomValue = RandomManager.GetUniversalRandomValue(0f, 100f);
        if (prob < randomValue)
            return;

        bool isMultiDungeon = false;
        var dungeonFlow = IngameMainFlowManager.Instance.CurrentFlowState as FlowStateStageDungeon;

        var heroSpecs = ListPool<SpecHero>.Get();

        List<int> deckHeroIds = new List<int>();
        if (dungeonFlow != null)
        {
            if (dungeonFlow.GetDungeonType() == DungeonType.Multi)
            {
                deckHeroIds = UserDataManager.Instance.GetAllMultiAssembleDeckHero();

                for (int i = 0; i < deckHeroIds.Count; i++)
                {
                    if (deckHeroIds[i] != 0)
                    {
                        var heroSpec = SpecDataManager.Instance.GetHeroSpec(deckHeroIds[i]);
                        heroSpecs.Add(heroSpec);
                    }
                }

                isMultiDungeon = true;
            }
        }

        if (isMultiDungeon == false)
        {
            deckHeroIds = UserDataManager.Instance.GetAllAssembleDeckHero();

            for (int i = 0; i < deckHeroIds.Count; i++)
            {
                if (deckHeroIds[i] != 0)
                {
                    var heroSpec = SpecDataManager.Instance.GetHeroSpec(deckHeroIds[i]);
                    heroSpecs.Add(heroSpec);
                }
            }
        }


        var count = gameEffectCodes.CalculateAssembleRandomSummonCount();
        var summonTasks = new List<UniTask>();
        for (var i = 0; i < count; i++)
        {
            if (heroSpecs.Count <= i)
                break;

            var heroSpec = heroSpecs[i];
            var characterStatData = UserDataManager.Instance.GetHeroSummonStatData(heroSpec.id);

            float yPos = -5f;
            if (assembleStone != null)
            {
                yPos = assembleStone.transform.localPosition.y - 5f;
            }

            var InitPos = new Vector2(Random.insideUnitCircle.x * 10f, yPos);
            var effect = IngameEffectFactory.Get("FX_Portal");
            effect.Initialize(InitPos, false);
            summonTasks.Add(IngameObjectManager.Instance.AddCharacterToField(heroSpec.id,
                characterStatData, InitPos,
                AllianceType.Summon, EnemyType.None));
        }

        await UniTask.WhenAll(summonTasks);
        await UniTask.Delay(500);
    }

    private async UniTask RemoveAssembleEffect()
    {
        if (assembleStone != null)
        {
            assembleStone.EndAnimation();

            await UniTask.Delay(2000);
            assembleStone.Remove();
            assembleStone = null;
        }

    }

    private async UniTask ForceRemove()
    {
        RemoveAssembleDebuff();
        RemoveBlackHole();
        assembleEffect.SetActive(false);
        //   assembleUI.SetActive(false);
        IngameObjectManager.Instance.RemoveSummonCharacter();

        foreach (var effect in fxAssembleLoop)
        {
            if (effect != null)
                effect.Remove();
        }

        // foreach (var effect in fxAssembleLoop2)
        // {
        //     if(effect != null)
        //         effect.Remove();
        // }
        fxAssembleLoop.Clear();
        // fxAssembleLoop2.Clear();

        if (assembleStone != null)
        {
            assembleStone.EndAnimation();
            assembleStone.Remove();
            assembleStone = null;
        }

        await UniTask.WaitForEndOfFrame();

    }

    private bool isAssembleBlackHole = false;

    private async UniTask SpawnAssemble()
    {
        if (assembleStone == null)
        {
            assembleStone =
                IngameEffectFactory.Get("FX_Stone_Statue_" + (statueData.BuildGrade + 1)) as FX_Stone_Statue;
            var gameEffectCodes = GlobalEffectCodeInfoManager.Instance.GetGameEffectCodes();
            var duration = gameEffectCodes.CalculateAssembleGravityDuration();

            var initPos = Vector2.zero;

            var dungeonFlow = IngameMainFlowManager.Instance.CurrentFlowState as FlowStateStageDungeon;

            if (dungeonFlow != null)
            {
                if (dungeonFlow.GetDungeonType() == DungeonType.Multi)
                {
                    initPos = new Vector2(0, -15);
                }
            }

            if(assembleStone != null)
                assembleStone.Initialize(initPos, false, duration, true, RemoveBlackHole, true);
            isAssembleBlackHole = true;
        }

        if(assembleStone != null)
            assembleStone.StartAnimation();

        cameraManager.SetCameraShack(10, 0.2f);
        await UniTask.Delay(500);

        if (IngameMainFlowManager.Instance.IsCombatState == false)
            return;

        AssembleDebuffEnemies();
        AssembleBlackHole();
        ReviveAllCharacter();
        await AssembleAbility();
    }

    private async UniTask AssembleAbility()
    {
        await RandomSpawnCharacter();
    }

    private void ReviveAllCharacter()
    {
        var gameEffectCodes = GlobalEffectCodeInfoManager.Instance.GetGameEffectCodes();
        var reviveHpRate = gameEffectCodes.CalculateAssembleReviveHpRate();

        if (reviveHpRate <= 0)
            return;

        foreach (var character in IngameObjectManager.Instance.GetCharacterAll())
        {
            if (character.IsAlive == true)
                continue;

            character.ForceSetNextState<CharacterStateRevive>();
            character.ForceSetHp(character.HP * reviveHpRate);
            CADebug.Log(ZString.Format("ReviveCharacter {0}, total hp : {1}, revive hp : {2}",
                character.GetCharacterStat().spec.id, character.HP, character.CurrentHp));
        }
    }

    private void AssembleBlackHole()
    {
        var gameEffectCodes = GlobalEffectCodeInfoManager.Instance.GetGameEffectCodes();
        assembleGravityPower = gameEffectCodes.CalculateAssembleGravityPower();
        foreach (var enemy in IngameObjectManager.Instance.GetEnemtList())
        {
            SetBlackHole(enemy);
        }
    }

    public void SetBlackHole(CharacterController enemy)
    {
        if (isAssembleBlackHole == false)
            return;
        if (isAssemble == false)
            return;

        if (enemy.IsAlive == false || enemy.IsBlackHole == true || enemy.enemyType == EnemyType.Boss)
            return;

        enemy.GetEffectCodeContainer().AddOrMergeEffectCode(
            new EffectCodeInfo(100009999, 0, assembleGravityPower, 5, 0, 0),
            null);
    }

    private void RemoveBlackHole()
    {
        isAssembleBlackHole = false;
        foreach (var enemy in IngameObjectManager.Instance.GetEnemtList())
        {
            enemy.GetEffectCodeContainer().RemoveEffectCode(100009999);
        }
    }

    private void AssembleDebuffEnemies()
    {
        var gameEffectCodes = GlobalEffectCodeInfoManager.Instance.GetGameEffectCodes();
        debuffAttackPowerRate = gameEffectCodes.CalculateAssembleDebuffEnemyAttackPowerRate();
        foreach (var enemy in IngameObjectManager.Instance.GetEnemtList())
        {
            SetAssembleDebuff(enemy);
        }
    }

    public void SetAssembleDebuff(CharacterController enemy)
    {
        if (isAssembleBlackHole == false)
            return;
        if (isAssemble == false)
            return;

        if (enemy.IsAlive == false)
            return;

        enemy.GetEffectCodeContainer().AddOrMergeEffectCode(
            new EffectCodeInfo(100009998, 0, -debuffAttackPowerRate),
            null);
    }

    private void RemoveAssembleDebuff()
    {
        foreach (var enemy in IngameObjectManager.Instance.GetEnemtList())
        {
            enemy.GetEffectCodeContainer().RemoveEffectCode(100009998);
        }
    }

    #endregion

    #region EnterFlow

    public void RunEnterFlow()
    {
        if (isEnterFlowRunning == true)
            return;

        isEnterFlowRunning = true;
        enterFlowRunner?.Clear();
        enterFlowRunner = new();
        enterFlowRunner.OnKilled += EnterFlowKilled;
        // enterFlowRunner.AddFlow(new EnterFlow_RestorePendingPurchases());
        enterFlowRunner.AddFlow(new EnterFlow_Tutorial());
        enterFlowRunner.AddFlow(new EnterFlow_DailyReward());
        enterFlowRunner.AddFlow(new EnterFlow_RollBookReward());
        //enterFlowRunner.AddFlow(new EnterFlow_DailySpin());
        enterFlowRunner.AddFlow(new EnterFlow_WelcomPackage());
        enterFlowRunner.AddFlow(new EnterFlow_RandomMythicalPackage());
        enterFlowRunner.AddFlow(new EnterFlow_OfflineReward());
#if USE_HORTOR_SDK
        enterFlowRunner.AddFlow(new EnterFlow_RestoreHortorPendingPurchases());
#else
        enterFlowRunner.AddFlow(new EnterFlow_RestorePendingPurchases());
#endif
        enterFlowRunner.AddFlow(new EnterFlow_SeasonPass());
        enterFlowRunner.AddFlow(new EnterFlow_LuckyAd());
        enterFlowRunner.StartRunFlow(EndEnterFlow);
    }


    private void EnterFlowKilled()
    {
        isEnterFlowRunning = false;
    }

    private void EndEnterFlow()
    {
    }

    #endregion

    #region GetItemSlot

    private int cnt = 0;

    private List<GetItemAlert> objReward = new List<GetItemAlert>();

    public void GetDropItem(Item rewards)
    {
        var slot = CreateGetItemSlot(rewards, cnt);

        for (int i = 0; i < objReward.Count; i++)
        {
            objReward[i].HideCanvasAlpha(objReward.Count - 1);

            if (i > 10)
            {
                objReward[0].RemoveSlot();
                objReward.RemoveAt(0);
                cnt--;

                for (int k = 0; k < objReward.Count; k++)
                {
                    objReward[k].ChangeIdx();
                }
            }
        }
    }

    public GetItemAlert CreateGetItemSlot(Item reward, int idx)
    {
        var slot = UnityPool<GetItemAlert>.Instance.Get(GetSkillNode().GetItemSlotParent());
        slot.CachedTr.localScale = Vector3.one;
        slot.Init(reward, idx);
        objReward.Add(slot);
        cnt++;
        return slot;
    }

    public void ItemAlertUpdate(float dt)
    {
        foreach (var value in objReward)
        {
            value.MoveAlert(dt);
        }
    }

    #endregion

    public void ReviveAllCharacterAndHp()
    {
        foreach (var character in IngameObjectManager.Instance.GetCharacterAll())
        {
            if (character.IsAlive == true)
            {
                character.ForceSetHp(character.HP);
                continue;
            }


            character.ForceSetNextState<CharacterStateRevive>();
            character.ForceSetHp(character.HP);
            CADebug.Log(ZString.Format("ReviveCharacter {0}, total hp : {1}, revive hp : {2}",
                character.GetCharacterStat().spec.id, character.HP, character.CurrentHp));
        }
    }

    public void OnClickChat()
    {
        SceneUIManager.Instance.RequestPushUI("Popup_Chatting");
    }

    #region Dummy

    // public bool isTown = false;
    public bool isReadyTown { get; set; }

    [SerializeField] private GameObject[] hideTownUI;

    // public bool IsTown()
    // {
    //     return isTown;
    // }
    //
    // public void ChangeTown(bool isTown)
    // {
    //     this.isTown = isTown;
    //     
    // }
    public void OnClickDummy()
    {
        if (UserDataManager.Instance.GetGuideQuestLevel() < SpecOptionDict.VillageUnlock)
        {
            AlertMessageManager.Instance.ShowAlertMessage(ZString.Format(LocalizationCache.Get("TOAST_GuideQuest_Lock"),
                SpecOptionDict.VillageUnlock));
            return;
        }

        if (CurrentGameMode == GameMode.Guild)
            return;

        // if(townBadge.activeSelf == true)
        //     townBadge.SetActive(false);
        if (CurrentGameMode != GameMode.Town)
        {
            if (CurrentGameMode == GameMode.Dungeon || isReadyTown == true)
            {
                return;
            }

            
            ConquestManager.Instance.ConquestGoTown(ConquestManager.Instance.SetSimpleProfile(), false);
        }
        else
        {
            if (isReadyTown == true)
                return;


            AppEventManager.SendAppEventVillageOpen((int)townTimer);
            townTimer = 0;
            isReadyTown = true;
            simpleTownImageSwapper.Swap(SimpleSwapType.Normal);
            txtBtnTown.text = LocalizationCache.Get("Return_Village");
            skillNode.ActiveTowerOfProofBtn(true);
            skillNode.ActiveGuildBtn(true);
            SetGameMode(GameMode.Stage);
            ActiveTownUi(true);
            IconTabTween(false);
            _ = GoFight();
            InGameBase.GetIngameBaseUI().GetJoystick().gameObject.SetActive(true);
            AudioController.PlayMusic("BGM_InGame");
        }
    }

    public void GotoTown(bool isOther)
    {
        isReadyTown = true;
        if (isOther)
        {
            InGameBase.GetIngameBaseUI().DoFadeBlack(true);
            ShowGuildGoToTown();
            ShowTowerOfProofLobbyGoToTown();
        }
        IngameObjectManager.Instance.ClearAllAiCharactersInField();
        townTimer = 0;
        simpleTownImageSwapper.Swap(SimpleSwapType.Disabled);
        txtBtnTown.text = LocalizationCache.Get("Return_Stage");

        _ = GoTown(isOther);
      
        ActiveTownUi(false);
        InGameBase.GetIngameBaseUI().GetJoystick().gameObject.SetActive(false);
        AudioController.PlayMusic("BGM_Town");
    }

    public void ChangeBtnTown()
    {
        txtBtnTown.text = LocalizationCache.Get("Return_Village");
    }
    private async UniTask GoFight()
    {
        UserDataManager.Instance.ClearOtherVillageData();
        GetStageInfoNode().ActiveStageEffect(false);

        InGameBase.GetIngameBaseUI().DoFadeBlack(true);
        ActiveTownBtnFalse();
        await UniTask.Delay(800);
        TownManager.Instance?.ResetTownData(false);
        TownHolder.Instance.Hide();
        IngameObjectManager.Instance.ClearAllAiCharactersInField();
        await UniTask.Delay(500);
        GetCameraManager().SetVirCam(1);

        InGameBase.GetIngameBaseUI().DoFadeBlack(false);
        GetSkillNode().GetStageCollectGuideBanner().ShowBanner(true);
        GetStageInfoNode().SetFailRepeatStageUI();
        await UniTask.Delay(1000);
        GetStageInfoNode().ActiveStageEffect(true);
        isReadyTown = false;
    }

    public void ActiveTownBtnFalse()
    {
        foreach (var btn in objConquestBtn)
        {
            btn.gameObject.SetActive(false);
        }
    }

    private async UniTask GoTown(bool isOther)
    {
        InGameBase.GetIngameBaseUI().DoFadeBlack(true);
        ActiveTownBtnFalse();
        await UniTask.Delay(800);
        skillNode.ActiveTowerOfProofBtn(false);
        skillNode.ActiveGuildBtn(false);
        await TownHolder.Instance.Show();
        // 가이드 퀘스트 진행시 마을 진입했을때 FocusCamera가 SetTownCamera 이전에 발생되어 제대로 가이드가 되지않아 순서 변경
        GetCameraManager().SetTownCamera();
        SetGameMode(GameMode.Town);
        await SpawnTownCharacter(isOther);
        if (isOther)
        {
            await UniTask.Delay(500);
        }
        InGameBase.GetIngameBaseUI().DoFadeBlack(false);
        TownManager.Instance.ResetTownData(isOther);
        IconTabTween(isOther);
        if (SpecOptionDict.ConquestUnLock <= UserDataManager.Instance.GetGuideQuestLevel())
        {
            objConquestBtn[isOther == false ? 0 : 1].SetActive(true);
        }
        //DeactivateAssembleMode();
        await UniTask.Delay(1000);
       
        
        isReadyTown = false;
    }

    private async UniTask SpawnTownCharacter(bool isOther)
    {
        if(isOther)
            return;
        
        bool isShow = true;
        var heroList = UserDataManager.Instance.GetAllDeckHero().ToList();
        int cnt = heroList.Count - SpecOptionDict.MaxAssembleSideHeroCount;

        var otherData = UserDataManager.Instance.GetOtherConquestData();
        if (isOther == true)
        {
            if (otherData != null && otherData.owner_conquest_deck_hero_ids != null)
            {
                heroList = otherData.owner_conquest_deck_hero_ids.HeroIds;
                cnt = otherData.owner_conquest_deck_hero_ids.HeroIds.Count;
            }
            else
            {
                return;
            }
        }
        
        var tasks = new UniTask[cnt];

        bool isFirst = false;
        for (int i = 0; i < cnt; i++)
        {
            if (heroList[i] != 0)
            {
                tasks[i] = IngameObjectManager.Instance.AddCharacter(AllianceType.Ai, heroList[i], i);
            }
        }

        await UniTask.WhenAll(tasks);
    }



    public void ActiveTownUi(bool isActive)
    {
        for (int i = 0; i < hideTownUI.Length; i++)
        {
            hideTownUI[i].SetActive(isActive);
        }

    }

    #endregion

    #region TownRedDot

    private Dictionary<BuildingType, bool> dicBuildLock = new Dictionary<BuildingType, bool>();
    [SerializeField] private GameObject townBadge;

    private void InitBuildLock()
    {
        for (int i = 1; i < (int)BuildingType.Max; i++)
        {
            dicBuildLock[(BuildingType)i] = TownSlotIsLock((BuildingType)i);
        }
    }

    private void IsCheckUnlockBuild()
    {
        // for (int i = 0; i < dicBuildLock.Count; i++)
        // {
        //     var data = dicBuildLock.ContainsKey((BuildingType)i);
        //     if (data == true)
        //     {
        //         if (TownSlotIsLock((BuildingType)i) == false)
        //         {
        //            // townBadge.SetActive(true);
        //         }
        //     }
        //
        // }
    }

    public bool TownSlotIsLock(BuildingType type)
    {
        var isLocked = false;
        var buildData = UserDataManager.Instance.GetUserVillageBuildData(type);
        switch (type)
        {
            case BuildingType.GuardianBuilding:
                if (buildData != null && buildData.BuildGrade > 0 || buildData.IsBuilding == true)
                {
                    return true;
                }

                isLocked = UserDataManager.Instance.GetGuideQuestLevel() < SpecOptionDict.BuildingGuardianUnlock;
                dicBuildLock[type] = isLocked;
                return isLocked;
            case BuildingType.AssembleStoneBuilding:
                if (buildData != null && buildData.BuildGrade > 0 || buildData.IsBuilding == true)
                {
                    return true;
                }

                isLocked = UserDataManager.Instance.GetGuideQuestLevel() < SpecOptionDict.BuildingAssembleUnlock;
                dicBuildLock[type] = isLocked;
                return isLocked;
            case BuildingType.TranscendStoneBuilding:
                if (buildData != null && buildData.BuildGrade > 0 || buildData.IsBuilding == true)
                {
                    return true;
                }

                isLocked = UserDataManager.Instance.GetGuideQuestLevel() < SpecOptionDict.BuildingTranscendUnlock;
                dicBuildLock[type] = isLocked;
                return isLocked;
            case BuildingType.HeroExpBuilding:
                if (buildData != null && buildData.BuildGrade > 0 || buildData.IsBuilding == true)
                {
                    return true;
                }

                isLocked = UserDataManager.Instance.GetGuideQuestLevel() < SpecOptionDict.BuildingHeroExpUnlock;
                dicBuildLock[type] = isLocked;
                return isLocked;
            case BuildingType.AppraisalBuilding:
                if (buildData != null && buildData.BuildGrade > 0 || buildData.IsBuilding == true)
                {
                    return true;
                }

                isLocked = UserDataManager.Instance.GetGuideQuestLevel() < SpecOptionDict.BuildingEquipUnlock;
                dicBuildLock[type] = isLocked;
                return isLocked;
        }


        return true;
    }

    #endregion

    #region Appevent

    public float appeventTimer = 0;
    public double appEventGold = 0;

    public float play_time = 0;
    public int play_count = 0;

    public void AppEventUpdate(float dt)
    {
        appeventTimer += dt;
        play_time += dt;
        if (appeventTimer > 60)
        {
            appeventTimer = 0;
            AppEventManager.SendAppEventSoftCurrencyEarned(appEventGold.ToString("F0"),
                ZString.Concat(UserDataManager.Instance.GetCoin()), ItemType.Gold, "InGameField");
        }
    }

    public void ResetPlayTime()
    {
        play_time = 0;
        play_count = 0;
    }

    public void AddPlayCount()
    {
        play_count++;
    }

    public void GetAppEventCurrency(Item item)
    {
        switch ((ItemType)item.ItemType)
        {
            case ItemType.Gold:
                appEventGold += CastHelper.Cast(item.ItemCount);
                break;
        }
    }

    #endregion

    #region Pvp

    [SerializeField] private PvpProfile[] pvpProfiles;
    // private bool isPvp = false;

    [SerializeField] private PGSlider pgSliderTimer;
    [SerializeField] private TextMeshProUGUI txtPvpRemainTime;

    [SerializeField] private GameObject objExitBtn;
    // public bool GetIsPvp()
    // {
    //     return isPvp;
    // }

    private bool isPvpFight = false;

    public bool GetIsPvpFight()
    {
        return isPvpFight;
    }

    private bool isEndPvp = false;

    public bool GetIsEndPvp()
    {
        return isEndPvp;
    }

    public void InitPvp()
    {
        IconTabTween(true);
        if (openedPanelIndex != -1)
            OnClickBottomMenu(openedPanelIndex);

        stageInfoNode.SetPvpUi();

        ChangeIsPvp(true);
        ChangeIsPvpFight(true);
        ChangeIsEndPvp(false);

        ActiveExitBtn(true);
        var myDeck = UserDataManager.Instance.GetPvpDeck();
        var opponentDeck = PvpManager.Instance.GetCachedOpponentDeck();

        pvpProfiles[0].RefreshMyData(myDeck, true);
        pvpProfiles[1].RefreshMyData(opponentDeck, false);



        pgSliderTimer.Value = 1;
        txtPvpRemainTime.SetTextFormat("{0}", (int)SpecOptionDict.PvpStageTime);
    }

    public void ActiveExitBtn(bool isActive)
    {
        objExitBtn.SetActive(isActive);
    }

    public void SetPvpHp()
    {
        pvpProfiles[0].InitSetHpData(true);
        pvpProfiles[1].InitSetHpData(false);
    }

    public void SetPvpUIHp()
    {
        pvpProfiles[0].InitUI();
        pvpProfiles[1].InitUI();
    }

    public void GetPvpProfile(bool isMy)
    {
        if (CurrentGameMode == GameMode.Pvp)
        {
            int value = isMy == true ? 0 : 1;
            pvpProfiles[value].RefreshHp(isMy);
        }
    }

    public float GetPvpRemainHp(bool isMy)
    {
        if (CurrentGameMode == GameMode.Pvp)
        {
            int value = isMy == true ? 0 : 1;
            return pvpProfiles[value].RemainHp();
        }

        return 0;
    }

    public void SetPvpAssemble(bool isFight)
    {
        AudioController.Play("SFX_Assemble");
        var myDeck = UserDataManager.Instance.GetPvpDeck();
        var opponentDeck = PvpManager.Instance.GetCachedOpponentDeck();

        MapSetting map = GameObject.Find("301(Clone)").transform.GetComponent<MapSetting>();

        if (isFight == true)
        {
            PvpAssemble(0, myDeck.StatueSkinId, map.SetAssembleStonePos(0).position, true);
            if (opponentDeck != null)
            {
                PvpAssemble(1, opponentDeck.StatueSkinId, map.SetAssembleStonePos(1).position, true);
            }
        }
        else
        {
            PvpAssemble(0, myDeck.StatueSkinId, map.SetAssembleStonePos(0).position, false);
            PvpAssemble(1, 1, map.SetAssembleStonePos(1).position, false);
        }
    }


    public void ChangeIsPvp(bool isActive)
    {
        if (isActive == true)
        {
            SetGameMode(GameMode.Pvp);
        }
        else
        {
            SetGameMode(GameMode.Stage);
        }

        IconTabTween(isActive);
    }

    public void ChangeIsPvpFight(bool isActive)
    {
        isPvpFight = isActive;
    }

    public void ChangeIsEndPvp(bool isActive)
    {
        isEndPvp = isActive;
    }

    public bool RemainPvpTimer(float currentTimer, float maxTimer)
    {
        float value = currentTimer / maxTimer;

        if (value <= 0)
        {
            value = 0;
            return true;
        }

        pgSliderTimer.Value = value;
        txtPvpRemainTime.SetTextFormat("{0}", (int)currentTimer);
        return false;
    }

    private FX_Stone_Statue[] pvpAssembleStone = new FX_Stone_Statue[2];

    private void PvpAssemble(int idx, int skinId, Vector3 initPos, bool isOn)
    {
        if (isOn == true)
        {
            var characterControll = new List<CharacterController>();

            if (pvpAssembleStone[idx] == null)
            {
                pvpAssembleStone[idx] =
                    IngameEffectFactory.Get("FX_Stone_Statue_Pvp_" + (skinId + 1)) as FX_Stone_Statue;
                pvpAssembleStone[idx].Initialize(initPos, false, 30, false, null);
                pvpAssembleStone[idx].transform.position = initPos;

                pvpAssembleStone[idx].transform.localScale = idx == 1 ? Vector3.one : new Vector3(-1, 1, 1);
            }

            pvpAssembleStone[idx].StartAnimation();
        }
        else
        {
            foreach (var effect in fxAssembleLoop)
            {
                if (effect != null)
                    effect.Remove();
            }

            fxAssembleLoop.Clear();

            for (int i = 0; i < pvpAssembleStone.Length; i++)
            {
                if (pvpAssembleStone[i] != null)
                {
                    pvpAssembleStone[i].Remove();
                    pvpAssembleStone[i] = null;
                }

            }
        }

    }

    public void OnClickPvpExit()
    {
        if (CurrentGameMode == GameMode.Pvp)
        {
            SceneUIManager.Instance.RequestPushUI("Popup_PVP_Run");
        }
        else
        {
            SceneUIManager.Instance.RequestPushUI("Popup_TowerIngameExit");
        }

    }

    #endregion

    #region Guild

    // private bool isGuild = false;

    // public bool IsGuild()
    // {
    //     return isGuild;
    // }
    //
    // public void ChangeIsGuild(bool isActive)
    // {
    //     isGuild = isActive;
    // }

    public void OnClickGuild()
    {
        if (UserDataManager.Instance.GetGuideQuestLevel() < SpecOptionDict.GuildUnlock)
        {
            AlertMessageManager.Instance.ShowAlertMessage(ZString.Format(LocalizationCache.Get("TOAST_GuideQuest_Lock"),
                SpecOptionDict.GuildUnlock));
            return;
        }

        if (CurrentGameMode == GameMode.Town)
            return;


        if (CurrentGameMode != GameMode.Dungeon && UserDataManager.Instance.GetMyGuildData() == null)
        {
            UserDataManager.Instance.UpdateQuest(QuestType.CHECK_GUILD, 1);
            var popup = SceneUIManager.Instance.RequestPushUI("Popup_GuildJoin");
            return;
        }

        GoToGuild();

    }

    public void GoToGuild(bool isForce = false)
    {
        if (CurrentGameMode != GameMode.Guild)
        {
            if (isForce == false)
            {
                if (CurrentGameMode == GameMode.Dungeon || isReadyTown == true)
                {
                    return;
                }
            }

            recountPanel.Hide();
            guildTopNode.Init(UserDataManager.Instance.GetMyGuildData());
            townTimer = 0;
            isReadyTown = true;
            simpleTownImageSwapper.Swap(SimpleSwapType.Disabled);
            txtBtnGuild.text = LocalizationCache.Get("Return_Stage");
            UserDataManager.Instance.SetGuardianEffect();
            //ForceRemove();
            _ = GoGuild();


            ActiveTownUi(false);
            InGameBase.GetIngameBaseUI().GetJoystick().gameObject.SetActive(false);
            AudioController.PlayMusic("BGM_Guild");
        }
        else
        {
            if (isForce == false)
            {
                if (isReadyTown == true)
                    return;
            }

            recountPanel.Show();
            IconTabTween(false);
            skillNode.ActiveGuild(false);
            AppEventManager.SendAppEventVillageOpen((int)townTimer);
            townTimer = 0;
            isReadyTown = true;
            simpleTownImageSwapper.Swap(SimpleSwapType.Normal);
            txtBtnGuild.text = LocalizationCache.Get("Guild_Title");
            SetGameMode(GameMode.Stage);
            ActiveTownUi(true);
            _ = GoFight();
            InGameBase.GetIngameBaseUI().GetJoystick().gameObject.SetActive(true);
            AudioController.PlayMusic("BGM_InGame");
        }
    }

    public void ShowGuildGoToTown()
    {
        if(CurrentGameMode != GameMode.Guild)
            return;
        recountPanel.Show();
        IconTabTween(false);
        skillNode.ActiveGuild(false);
        townTimer = 0;
        simpleTownImageSwapper.Swap(SimpleSwapType.Normal);
        txtBtnGuild.text = LocalizationCache.Get("Guild_Title");
        ActiveTownUi(true);
        GetSkillNode().GetStageCollectGuideBanner().ShowBanner(true);
        InGameBase.GetIngameBaseUI().GetJoystick().gameObject.SetActive(false);

    }

    public void SetTownButtonImag(SimpleSwapType type)
    {
        simpleTownImageSwapper.Swap(SimpleSwapType.Normal);
    }

    public async UniTask GetGuildList(int guildId, Action onAction = null, bool Indicator = true)
    {
        if (UserDataManager.Instance.guildMembers.Count == 0 || UserDataManager.Instance.isRefreshGuild == false)
        {
            UserDataManager.Instance.guildMembers.Clear();
            if (Indicator == false)
            {
                LoadingIndicator.ShowIndicator();
            }

            var response = await GrpcGuild.GuildGrpcManager.Instance.GetGuildInfoRequestAsync(guildId);
            if (response.IsError)
            {
                LoadingIndicator.HideIndicator();
                // GrpcGuild.GuildGrpcManager.Instance.GuildErrorCode((int)response.CommonResponseData.StatusCode);
                UserDataManager.Instance.isRefreshGuild = false;
                return;
            }

            LoadingIndicator.HideIndicator();
            UserDataManager.Instance.isRefreshGuild = false;
            UserDataManager.Instance.guildMembers.AddRange(response.GuildInfo.GuildMembers);

            _ = UserDataManager.Instance.SetGuildBriefInfoRequest(response.GuildInfo.Guild.GuildId, null);
            onAction?.Invoke();
        }
    }

    private async UniTask GoGuild()
    {
        CloseTab();
        InGameBase.GetIngameBaseUI().DoFadeBlack(true);
        SceneUIManager.Instance.RequestPushUI("Guildintro");
        AudioController.Play("SFX_Guild_Gate_Open");
        await UniTask.Delay(800);
        await TownHolder.Instance.Show();
        SetGameMode(GameMode.Guild);
        skillNode.ActiveGuild(true);
        IconTabTween(true);
        await GetGuildList(UserDataManager.Instance.GetMyGuildData().GuildId, Indicator: false);
        await SpawnGuildCharacter();

        GetCameraManager().SetGuildCamera();
        //TownManager.Instance.ResetTownData(true);
        //DeactivateAssembleMode();
        await UniTask.Delay(800);
        InGameBase.GetIngameBaseUI().DoFadeBlack(false);
        GetCameraManager().cameraGuildController.EnterGuildSetCamera();
        await UniTask.Delay(1000);
        isReadyTown = false;
    }

    public async UniTask GoTowerOfProofLobby()
    {
        if (CurrentGameMode == GameMode.TowerOfProofLobby)
            return;

        var season = SpecDataManager.Instance.GetCurrentTowerSeason();
        if (season == null)
            return;

        TowerRankingManager.Instance.Initialize();
        CloseTab();
        InGameBase.GetIngameBaseUI().DoFadeBlack(true);
        SetGameMode(GameMode.TowerOfProofLobby);
        ActiveTownUi(false);
        skillNode.ActiveTowerOfProof(true);
        towerTopNode.gameObject.SetActive(true);
        await TopHolder.Instance.Show();
        await UniTask.Delay(500);
        GetCameraManager().SetTowerOfProofTownCamera();
        await UniTask.Delay(500);
        InGameBase.GetIngameBaseUI().GetJoystick().gameObject.SetActive(false);
        InGameBase.GetIngameBaseUI().DoFadeBlack(false);
        await UniTask.Delay(1000);
        isReadyTown = false;
    }

    private async UniTask SpawnGuildCharacter()
    {
        int cnt = UserDataManager.Instance.guildMembers.Count;
        var tasks = new UniTask[cnt];

        bool isFirst = false;

        if (cnt > 10)
            cnt = 10;

        for (int i = 0; i < cnt; i++)
        {
            var data = JsonUtility.FromJson<GuildMemberMetaData>(
                UserDataManager.Instance.guildMembers[i].MemberMetadata);

            if (data == null)
                break;
            if (data.MainHeroId != 0)
            {
                Debug.Log("Check Character");
                tasks[i] = IngameObjectManager.Instance.AddGuildCharacter(AllianceType.Ai, data.MainHeroId, i,
                    UserDataManager.Instance.guildMembers[i]);
            }

        }

        await UniTask.WhenAll(tasks);
    }

    #endregion

    #region IsInSummonCutScene

    public bool IsInSummonCutScene { get; set; }

    #endregion

    #region Tower Of Proof

    public void OnClickTowerOfProof()
    {
        if (UserDataManager.Instance.GetGuideQuestLevel() < SpecOptionDict.TowerOfProofUnlock)
        {
            AlertMessageManager.Instance.ShowAlertMessage(ZString.Format(LocalizationCache.Get("TOAST_GuideQuest_Lock"),
                SpecOptionDict.TowerOfProofUnlock));
            return;
        }

        if (CurrentGameMode == GameMode.Stage)
        {
            if (isReadyTown == true)
                return;

            CloseTab();
            isReadyTown = true;
            recountPanel.Hide();
            IconTabTween(true);
            _ = GoTowerOfProofLobby();
            towerOfProofBanner.ChangeTextLabel(LocalizationCache.Get("Return_Stage"));
            AudioController.PlayMusic("BGM_Tower_Lobby");
        }
        else if (CurrentGameMode == GameMode.TowerOfProofLobby)
        {
            if (isReadyTown == true)
                return;

            isReadyTown = true;
            recountPanel.Show();
            IconTabTween(false);
            skillNode.ActiveTowerOfProof(false);
            towerTopNode.gameObject.SetActive(false);
            TopHolder.Instance.Hide();
            SetGameMode(GameMode.Stage);
            ActiveTownUi(true);
            _ = GoFight();
            towerOfProofBanner.ChangeTextLabel(LocalizationCache.Get("Tower_Title"));
            InGameBase.GetIngameBaseUI().GetJoystick().gameObject.SetActive(true);
            AudioController.PlayMusic("BGM_InGame");
        }
    }
    
    public void ShowTowerOfProofLobbyGoToTown()
    {
        if(CurrentGameMode != GameMode.TowerOfProofLobby)
            return;
        recountPanel.Show();
        IconTabTween(false);
        skillNode.ActiveTowerOfProof(false);
        towerTopNode.gameObject.SetActive(false);
        TopHolder.Instance.Hide();
        ActiveTownUi(true);
        towerOfProofBanner.ChangeTextLabel(LocalizationCache.Get("Tower_Title"));
        GetSkillNode().GetStageCollectGuideBanner().ShowBanner(true);
        InGameBase.GetIngameBaseUI().GetJoystick().gameObject.SetActive(false);
    }

    public void SetHideTowerStage()
    {
        foreach (var obj in HideTowerStage)
        {
            obj.SetActive(false);
        }
    }

    public async void OnClickTowerStage(bool isTowerStage)
    {
        if (isTowerStage == false)
        {
            SetGameMode(GameMode.TowerOfProofLobby);
            recountPanel.Hide();
            GetTowerInGameTopNode().gameObject.SetActive(false);
            ActiveTownUi(false);
            skillNode.ActiveTowerOfProof(true);
            towerTopNode.gameObject.SetActive(true);
            await TopHolder.Instance.Show();
            skillNode.GetObjTowerBottom().SetActive(false);
            GetCameraManager().SetTowerOfProofTownCamera();
            SceneUIManager.Instance.RequestPushUI("Popup_TowerLobby");
            await UniTask.Delay(500);
            InGameBase.GetIngameBaseUI().GetJoystick().gameObject.SetActive(false);
            InGameBase.GetIngameBaseUI().DoFadeBlack(false);
            AudioController.PlayMusic("BGM_Tower_Lobby");

            await UniTask.Delay(1000);
            isReadyTown = false;
        }
        else
        {
            recountPanel.Show();
            // ActiveTownUi(true);
            InGameBase.GetIngameBaseUI().GetJoystick().gameObject.SetActive(true);
        }
    }

    private void OnTowerSeasonEnd(SpecTowerSeason obj)
    {
        // season end!
        if (CurrentGameMode == GameMode.TowerOfProofLobby)
        {
            SceneUIManager.Instance.PopAllPopup();
            OnClickTowerOfProof();
            ShowTowerSeasonEndNotice(null);
        }
    }

    public void ShowTowerSeasonEndNotice(Action okAction)
    {
        var alertData = new PopupAlertData(
            "Popup_TowerSeasonEnd_Title",
            "Popup_TowerSeasonEnd_Desc",
            true,
            "Common_Confirm",
            "", true);
        SceneUIManager.Instance.RequestPushUI("Popup_Alert", alertData, _ => okAction?.Invoke());
    }

    #endregion

    #region Conquest

    [Header("Conquest")] [SerializeField] private GameObject[] objConquestBtn;

    [SerializeField] private PGSlider pgConquestSliderTimer;
    [SerializeField] private TextMeshProUGUI txtConquestRemainTime;
    [SerializeField] private GameObject objConquestExitBtn;

    [SerializeField] private ConquestProfile conquestProfiles;

    public void OnClickOpenMyConquestPopup()
    {
        if(SpecOptionDict.ConquestUnLock > UserDataManager.Instance.GetGuideQuestLevel())
            return;
        
        SceneUIManager.Instance.RequestPushUI("Popup_Conquest_Capture");
    }

    public void OnClickOpenMyConquestOtherUserPopup()
    {
        if(SpecOptionDict.ConquestUnLock > UserDataManager.Instance.GetGuideQuestLevel())
            return;
        
        SceneUIManager.Instance.RequestPushUI("Popup_Conquest_Capture_OtherUser");
    }

    public void InitConquest()
    {
        IconTabTween(true);
        if (openedPanelIndex != -1)
            OnClickBottomMenu(openedPanelIndex);

        stageInfoNode.SetPvpUi();

        ChangeIsConquest(true);
        ChangeIsConquestFight(true);
        ChangeIsConquestFightEnemy(true);
        ChangeIsEndConquest(false);

        ActiveExitConquestBtn(true);

        // var myDeck = UserDataManager.Instance.GetConquestDeck();
        // var opponentDeck = PvpManager.Instance.GetCachedOpponentDeck();
        //
        // pvpProfiles[0].RefreshMyData(myDeck,true);
        // pvpProfiles[1].RefreshMyData(opponentDeck,false);


        pgConquestSliderTimer.Value = 1;
        //txtConquestRemainTime.SetTextFormat("{0}",(int)SpecOptionDict.PvpStageTime);
    }
    
    public void SetConquestAssemble(bool isFight)
    {
        var myDeck = UserDataManager.Instance.GetConquestDeck();

        MapSetting map = GameObject.Find("601(Clone)").transform.GetComponent<MapSetting>();

        if (isFight == true)
        {
            ConquestAssemble(0, myDeck.StatueSkinId, map.SetPvpPos(true, 0).position, true);
        }
        else
        {
            ConquestAssemble(0, myDeck.StatueSkinId, map.SetPvpPos(true, 0).position, false);
        }
    }
    
    private void ConquestAssemble(int idx, int skinId, Vector3 initPos, bool isOn)
    {
        if (isOn == true)
        {
            if (pvpAssembleStone[idx] == null)
            {
                pvpAssembleStone[idx] =
                    IngameEffectFactory.Get("FX_Stone_Statue_Pvp_" + (skinId + 1)) as FX_Stone_Statue;
                pvpAssembleStone[idx].Initialize(initPos, false, 30, false, null);
                pvpAssembleStone[idx].transform.position = initPos;

                pvpAssembleStone[idx].transform.localScale = idx == 1 ? Vector3.one : new Vector3(-1, 1, 1);
            }

            pvpAssembleStone[idx].StartAnimation();
        }
        else
        {
            foreach (var effect in fxAssembleLoop)
            {
                if (effect != null)
                    effect.Remove();
            }

            fxAssembleLoop.Clear();

            for (int i = 0; i < pvpAssembleStone.Length; i++)
            {
                if (pvpAssembleStone[i] != null)
                {
                    pvpAssembleStone[i].Remove();
                    pvpAssembleStone[i] = null;
                }

            }
        }

    }

    public void ChangeIsConquest(bool isActive)
    {
        if (isActive == true)
        {
            SetGameMode(GameMode.Conquest);
        }
        else
        {
            SetGameMode(GameMode.Stage);
        }

        IconTabTween(isActive);
    }

    private bool isConquestFight = false;
    private bool isConquestEnemyFight = false;
    
    public bool GetIsConquestFightEnemy()
    {
        return isConquestEnemyFight;
    }
    
    public void ChangeIsConquestFightEnemy(bool isActive)
    {
        isConquestEnemyFight = isActive;
    }
    
    public bool GetIsConquestFight()
    {
        return isConquestFight;
    }

    private bool isEndConquest = false;

    public bool GetIsEndConquest()
    {
        return isEndConquest;
    }

    public void ChangeIsConquestFight(bool isActive)
    {
        isConquestFight = isActive;
    }

    public void ChangeIsEndConquest(bool isActive)
    {
        isEndConquest = isActive;
    }

    public void ActiveExitConquestBtn(bool isActive)
    {
        objConquestExitBtn.SetActive(isActive);
    }

    public bool RemainConquestTimer(float currentTimer, float maxTimer)
    {
        float value = currentTimer / maxTimer;

        if (value <= 0)
        {
            value = 0;
            return true;
        }

        pgConquestSliderTimer.Value = value;
        //txtConquestRemainTime.SetTextFormat("{0}",(int)currentTimer);
        return false;
    }

    public void SetConquestHp()
    {
        conquestProfiles.InitSetHpData(false);
    }

    public float GetConquestRemainHp(bool isMy)
    {
        if (CurrentGameMode == GameMode.Conquest)
        {
            return conquestProfiles.RemainHp();
        }

        return 0;
    }

    public void GetConquestProfile(bool isMy)
    {
        if (CurrentGameMode == GameMode.Conquest)
        {
            conquestProfiles.RefreshHp(isMy);
        }
    }

    public void SetConquestUI()
    {
        conquestProfiles.RefreshProfile(ConquestManager.Instance.GetGetCachedConquestSimpleProfile());
    }

    public void OnClickConquestExit()
    {
        if (CurrentGameMode == GameMode.Conquest)
        {
            SceneUIManager.Instance.RequestPushUI("Popup_Conquest_Run");
        }
    }

    #endregion
}
