using System.Collections.Generic;
using WholeMart;

/// <summary>
/// RewardData의 묶음 관리 클래스
/// </summary>
public class RewardBundle
{
    public bool Empty => rewards.Count == 0;
    public List<RewardData> rewards = new();

    public void Add(IReward type, long amount)
    {
        RewardData reward = null;
        for (var i = 0; i < rewards.Count; i++)
        {
            if (reward.Reward.RewardType == rewards[i].Reward.RewardType && reward.Reward.RewardId == rewards[i].Reward.RewardId)
            {
                reward = rewards[i];
                break;
            }
        }
        if (reward == null)
        {
            reward = new RewardData(type, amount);
            rewards.Add(reward);
        }
        else
        {
            reward.AddAmount(amount);
        }
    }

    public void Add(RewardBundle bundle)
    {
        foreach (var data in bundle.rewards)
        {
            Add(data.Reward, data.Amount);
        }
    }
}

/// <summary>
/// 아이템 리워드 정보 클래스
/// </summary>
public class RewardData
{
    public IReward Reward { get; private set; }
    public long Amount { get; private set; }

    public RewardData(IReward reward, long amount)
    {
        Reward = reward;
        Amount = amount;
    }

    public void SetAmount(long value)
    {
        Amount = value;
    }

    public void AddAmount(long value)
    {
        Amount += value;
    }
}
