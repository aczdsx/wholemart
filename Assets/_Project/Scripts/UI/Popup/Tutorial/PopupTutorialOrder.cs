using RabbitDog.UIManagements;
using UnityEngine;
using WholeMart;
using WholeMart.Common;

[RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupTutorialOrder)]
public class PopupTutorialOrder : UILayer
{
    [SerializeField] private Animator tutorialAnimator;
    [SerializeField] private BMButton continueButton;

    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        tutorialAnimator.Play("Ingame_Order 0");
        continueButton.SetClickableState(false);
    }

    public void AnimationCallback(string eventName)
    {
        continueButton.SetClickableState(true);
    }
}
