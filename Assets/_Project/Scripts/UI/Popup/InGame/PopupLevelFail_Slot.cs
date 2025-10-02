using RabbitDog.UIManagements;
using UnityEngine;
using WholeMart.InGame;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Overlay, UILayerAddressConstants.PopupLevelFail_Slot)]
    public class PopupLevelFail_Slot : PopupLevelFail
    {
        [SerializeField] private RectTransform outOfSlotHighlight;
        [SerializeField] private GameObject firstTimeGuide;

        protected override void OnPreEnter(object param)
        {
            base.OnPreEnter(param);
            var slotRoot = popupData.context.SlotController.transform;
            Vector3 screenPos = InGameManager.MainCamera.WorldToScreenPoint(slotRoot.position);
            var parentRect = outOfSlotHighlight.parent.GetComponent<RectTransform>();
            var x = screenPos.x * parentRect.rect.width / Screen.width;
            var y = screenPos.y * parentRect.rect.height / Screen.height;
            outOfSlotHighlight.anchoredPosition = new Vector2(x, y);
                
            var basicData = UserDataManager.Instance.GetBasicData();
            firstTimeGuide.SetActive(basicData.ExtraTryCount == 0);
        }
    }
}
