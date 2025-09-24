using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VInspector;

public class UIConditionalButton : MonoBehaviour
{
    #region field - serialized

    [Tab("Required")]
    [SerializeField] private GameObject goEnable;
    [SerializeField] private GameObject goDisable;
    [EndTab]

    [Tab("Optional")]
    [SerializeField] private bool canClickWhenDisableState = false;
    [SerializeField] private bool canClickWhenMaxState = false;
    [SerializeField] private GameObject goMax;
    [SerializeField] private List<TMP_Text> txtValues;
    [SerializeField] private List<Image> imgCurrencies;
    [EndTab]

    #endregion

    #region field - normal

    public enum eState
    {
        ENABLE,
        DISABLE,
        MAX
    }

    private eState _state = eState.DISABLE;
    private List<Color> _originTextColors = new();
    private bool _isInitialized = false;

    #endregion


    #region public

    public eState State => _state;
    public UnityEvent ClickEvent;

    /// <summary>
    /// 버튼 상태 변경
    /// </summary>
    public void SetState(bool isEnable)
    {
        SetState(isEnable, false);
    }

    /// <summary>
    /// 버튼 상태 변경
    /// </summary>
    public void SetState(bool isEnable, bool isMax)
    {
        _state = isMax ? eState.MAX : (isEnable ? eState.ENABLE : eState.DISABLE);

        goEnable.SetActive(_state == eState.ENABLE);
        if (goDisable != null) goDisable.SetActive(_state == eState.DISABLE);
        if (goMax != null) goMax.SetActive(_state == eState.MAX);
    }

    /// <summary>
    /// 버튼 안 숫자텍스트 변경
    /// </summary>
    /// <param name="str"></param>
    public void SetValueText(string str)
    {
        foreach (var txt in txtValues) txt.text = str;
    }

    /// <summary>
    /// 밸류 텍스트 컬러
    /// </summary>
    public void SetValueTextColor(bool isOn, Color offColor)
    {
        if (!txtValues.Any()) return;

        if (!_isInitialized)
        {
            _originTextColors.Clear();
            foreach (var txt in txtValues)
            {
                _originTextColors.Add(txt.color);
            }

            _isInitialized = true;
        }

        foreach (var txt in txtValues) txt.color = isOn ? _originTextColors[txtValues.IndexOf(txt)] : offColor;
    }

    // /// <summary>
    // /// 재화 아이콘 변경
    // /// </summary>
    // /// <param name="type"></param>
    // public void SetCurrencyIcon(eCurrencyType type)
    // {
    //     if (imgCurrency != null) imgCurrency.SetSprite(Facade.Spec.SpecItem.Get((int) type).GetIconName());
    //     if (imgCurrency2 != null) imgCurrency2.SetSprite(Facade.Spec.SpecItem.Get((int) type).GetIconName());
    // }

    public void OnClick()
    {
        if (!canClickWhenDisableState && _state is eState.DISABLE)
        {
            return;
        }

        if (!canClickWhenMaxState && _state is eState.MAX)
        {
            return;
        }

        ClickEvent?.Invoke();
        SoundManager.PlayClick();
    }

    #endregion


    #region private

    #endregion


    #region lifecycle

    #endregion
}
