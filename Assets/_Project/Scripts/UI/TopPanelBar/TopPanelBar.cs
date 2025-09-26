using RabbitDog.UIManagements;
using RabbitDog.Utility;
using UnityEngine;
using WholeMart;

[RegisterUILayer(UILayerType.Overlay, UILayerAddressConstants.TopPanelBar)]
public class TopPanelBar : UILayer
{
    private static int inc;

    public static void AddToUILayer(UILayer targetUI, params TopPanelType[] ownPanelTypes)
    {
        SceneUILayerManager.Instance.PushUILayerAsync<TopPanelBar>($"TopPanelBar_{inc++}", (targetUI, ownPanelTypes)).Forget();
    }

    [SerializeField] private RectTransform panelParent;

    private TopPanelType[] usePanelTypes;
    public TopPanelType[] UsePanelTypes => usePanelTypes;

    private UILayer targetUI;
    public UILayer TargetUI => targetUI;

    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        (targetUI, usePanelTypes) = ((UILayer, TopPanelType[])) param;
        TopPanelSingleUseHelper.Instance.Push(this);
        SceneUILayerManager.OnUITransitionEvent += OnUITransitionEvent;
    }

    protected override void OnPreExit()
    {
        base.OnPreExit();
        TopPanelSingleUseHelper.Instance.Pop(this);
        SceneUILayerManager.OnUITransitionEvent -= OnUITransitionEvent;
    }

    private void OnUITransitionEvent(UILayerTransition transaction, string uiKey, UILayer ui)
    {
        if (transaction == UILayerTransition.Exiting && ui == targetUI)
        {
            SceneUILayerManager.Instance.PopUILayer(this);
        }
    }

    protected override void OnBackButton(ref bool offPrevUI)
    {
        offPrevUI = true;
    }

    public void AddPanel(TopPanelType type, RectTransform panel)
    {
        panel.SetParent(panelParent, false);
        TopPanelSingleUseHelper.Instance.ApplyLayout(type, panel);
    }
}
