using CookApps.BadWordFilter;
using RabbitDog.UIManagements;
using TMPro;
using UnityEngine;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupChangeName)]
    public class PopupChangeName : UILayer 
    {
        [SerializeField] private TMP_InputField nameInputField;
        [SerializeField] private GameObject warning;

        protected override void OnPreEnter(object param)
        {
            base.OnPreEnter(param);
            var basicData = UserDataManager.Instance.GetBasicData();
            nameInputField.text = basicData.GetNickName();
            warning.SetActive(false);
        }

        public void OnValueChangedName()
        {
            if (string.IsNullOrEmpty(nameInputField.text) || nameInputField.text.Length < 3 || CookAppsBadWordFilter.Contains(nameInputField.text))
            {
                warning.SetActive(true);
            }
            else
            {
                warning.SetActive(false);
            }
        }
        
        public void OnClickChangeName()
        {
            if (string.IsNullOrEmpty(nameInputField.text) || nameInputField.text.Length < 3)
            {
                AlertMessageManager.Instance.ShowAlertMessage(LocalizationManager.Instance.GetString("PopupProfile_NickName_Warning_Too_Short"));
                return;
            }
            
            if (CookAppsBadWordFilter.Contains(nameInputField.text))
            {
                AlertMessageManager.Instance.ShowAlertMessage(LocalizationManager.Instance.GetString("PopupProfile_NickName_Warning_BadWord"));
                return;
            }
            
            var basicData = UserDataManager.Instance.GetBasicData();
            basicData.SetNickName(nameInputField.text);
            CloseThisUILayer();
            AlertMessageManager.Instance.ShowAlertMessage(LocalizationManager.Instance.GetString("PopupProfile_NickName_Warning_Success"));
        }
    }
}
