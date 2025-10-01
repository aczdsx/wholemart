using RabbitDog.UIManagements;
using UnityEngine;
using WholeMart;
using WholeMart.Common;

[RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupTutorialOrder)]
public class PopupTutorialOrder : UILayer
{
    [SerializeField] private Animator tutorialAnimator;
    [SerializeField] private AnimationEventHandler animationEventHandler;
    [SerializeField] private BMButton continueButton;

    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        animationEventHandler.OnEvent += AnimationCallback;
        tutorialAnimator.Play("Ingame_Order 0");
        continueButton.SetClickableState(false);
    }

    protected override void OnPreExit()
    {
        base.OnPreExit();
        animationEventHandler.OnEvent -= AnimationCallback;
    }

    private void AnimationCallback(string eventName)
    {
        continueButton.SetClickableState(true);
    }
}
