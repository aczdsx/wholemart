using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

[DisallowMultipleComponent]
public class TextLocalizer : MonoBehaviour
{
    #region rect

    #endregion

    #region public

    public bool Done => _done;

    public virtual void UpdateText()
    {
        if (string.IsNullOrEmpty(key))
        {
            _done = true;
            return;
        }

        if (_text == null)
        {
            _done = true;
            return;
        }

        _done = true;
    }

#if UNITY_EDITOR
    public void SetKey(string str)
    {
        key = str;
    }
#endif

    #endregion


    #region protected

    #endregion


    #region private

    [SerializeField] protected string key;
    protected TMP_Text _text;
    protected bool _done = false;

    #endregion


    #region lifecycle

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
    }

    private async void OnEnable()
    {
    }

    private void OnDisable()
    {
    }

    private void OnDestroy()
    {
    }

    #endregion
}
