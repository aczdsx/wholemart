using TMPro;
using UnityEngine;

public class TopPanel_Heart : TopPanelBase
{
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject plusBtn;
    
    public override TopPanelType PanelType => TopPanelType.Heart;

    private void OnEnable()
    {
        // UserDataManager.OnJewelChanged += JewelChanged;

        // JewelChanged(UserDataManager.Instance.UserWallet.Jewel);
    }

    private void OnDisable()
    {
        // UserDataManager.OnJewelChanged -= JewelChanged;∞
    }

    private void JewelChanged(int jewel)
    {
        currencyText.text = $"{jewel:N0}";
    }
    
    public void OnClick()
    {
        
    }
}
