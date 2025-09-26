public class TopPanel_Coin : TopPanelBase
{
    public override TopPanelType PanelType => TopPanelType.Coin;

    private void OnEnable()
    {
        // UserInfoManager.OnGoldChanged += GoldChanged;

        // GoldChanged(UserInfoManager.Instance);
    }

    private void OnDisable()
    {
        // UserDataManager.OnGoldChanged -= CoinChanged;
    }

    private void CoinChanged(int coin)
    {
        currencyText.text = $"{coin:N0}";
    }
    
    public void OnClick()
    {
        
    }
}