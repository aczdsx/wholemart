using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using WholeMart.UI;


public class LobbyHudBase : MonoBehaviour
{
    [SerializeField] protected int order;
    [SerializeField] protected GameObject goReward;
    [SerializeField] protected Animator animReward;
    [SerializeField] protected List<TMP_Text> txtRewards;

    public int Order => order;

    protected AnimationEventHandler _animEvent;
    
    public virtual bool IsNeedSequence(LobbyEnterInfo enterInfo)
    {
        return false;
    }

    public virtual IEnumerator ShowRewardSequence()
    {
        yield return null;
    }

    protected virtual void OnEnable()
    {
        if (goReward != null)
            goReward.SetActive(false);
    }
}

