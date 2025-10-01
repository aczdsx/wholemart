using RabbitDog.UIManagements;
using TMPro;
using UnityEngine;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupChangeName)]
    public class PopupChangeName : UILayer 
    {
        [SerializeField] private TMP_InputField nameInputField;

        protected override void OnPreEnter(object param)
        {
            base.OnPreEnter(param);
            // var basicInfo = UserDataManager.Instance.GetUserData<UserBasicInfoData>();
            // nameInputField.text = basicInfo.GetUserBasicInfo().NickName;
        }

        public void OnClickChangeName()
        {
            if (string.IsNullOrEmpty(nameInputField.text) || nameInputField.text.Length < 3)
            {
                AlertMessageManager.Instance.ShowAlertMessage(LocalizationManager.Instance.GetString("Nickname_TooShort"));
                return;
            }
            var basicData = UserDataManager.Instance.GetBasicData();
            basicData.SetNickName(nameInputField.text);
            CloseThisUILayer();
        }
    }
}
