// using UnityEngine;
//
// public class PopupTutorialOrder : PopupBase
// {
//     [SerializeField] private Animator tutorialAnimator;
//     [SerializeField] private AnimationEventHandler animationEventHandler;
//     [SerializeField] private UIConditionalButton continueButton;
//
//     protected override void Awake()
//     {
//         base.Awake();
//         animationEventHandler.OnEvent.AddListener(AnimationCallback);
//     }
//
//     protected override void OnDestroy()
//     {
//         base.OnDestroy();
//         animationEventHandler.OnEvent.RemoveListener(AnimationCallback);
//     }
//
//     public override void Show()
//     {
//         base.Show();
//         tutorialAnimator.Play("Ingame_Order 0");
//         continueButton.SetState(false);
//     }
//
//     private void AnimationCallback(string eventName)
//     {
//         continueButton.SetState(true);
//     }
// }
