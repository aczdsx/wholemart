using Cysharp.Text;
using TMPro;
using UnityEngine;
using WholeMart;
using WholeMart.Common;

public class CellItemViewModuleAmount : CellItemViewModuleBase
{
    [Header("Required")]
    [SerializeField] private TMP_Text txtAmount;

    [Header("Optional")]
    [SerializeField] private GameObject goTime;
    [SerializeField] private TMP_Text txtTime;

    public override void Init(RewardData data)
    {
        base.Init(data);

        switch (data.Reward.RewardType)
        {
            case RewardType.Buff:
                {
                    var amount = (int)data.Amount;
                    if (goTime != null)
                    {
                        txtAmount.gameObject.SetActive(false);
                        goTime.SetActive(true);

                        txtTime.text = amount.ToLeftTimeStringForItem();
                    }
                    else
                    {
                        txtAmount.gameObject.SetActive(true);
                        txtAmount.text = amount.ToLeftTimeStringForItem();
                    }
                    break;
                }
            default:
                {
                    txtAmount.gameObject.SetActive(true);
                    if (goTime != null) goTime.SetActive(false);

                    txtAmount.gameObject.SetActive(true);
                    if (data.Reward.RewardType == RewardType.Asset && data.Reward.RewardId == (int)AssetType.Coin)
                        txtAmount.SetText(data.Amount);
                    else if (data.Amount > 1)
                        txtAmount.SetTextFormat("x{0}", data.Amount);
                    else
                        txtAmount.gameObject.SetActive(false);
                    break;
                }
        }
    }
}
