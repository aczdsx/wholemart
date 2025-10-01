using System.Collections.Generic;
using System.Linq;
using RabbitDog;
using TMPro;
using UnityEngine;
using WholeMart;

public class SlotMileStone : CachedMonoBehaviour
{
    [SerializeField] private CellItemViewCommon cellItem;
    [SerializeField] private List<TMP_Text> txtLevels;
    [SerializeField] private GameObject goLock;
    [SerializeField] private GameObject goRewarded;
    [SerializeField] private GameObject goLast;

    private int _level;
    private MileStoneData _data;

    public void SetData(int level)
    {
        _level = level;
        var userMileStone = UserDataManager.Instance.GetMileStoneData();
        _data = userMileStone.MileStones.FirstOrDefault(x => x.Spec.challenge_step == level);
        UpdateView();
    }

    private void UpdateView()
    {
        var reward = _data.Spec.RewardGroups[0];
        cellItem.SetData(new RewardData(reward, reward.RewardAmount), null);

        foreach (var txtLevel in txtLevels)
        {
            txtLevel.text = _level.ToString();
        }

        var userMileStone = UserDataManager.Instance.GetMileStoneData();
        goLock.SetActive(!_data._isRewarded && !_data.CanReward(userMileStone.Point));
        goRewarded.SetActive(_data._isRewarded);
        goLast.SetActive(_level == userMileStone.MaxLevel);
    }
}
