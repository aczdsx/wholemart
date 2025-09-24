/*
* Copyright (c) CookApps.
*/

using Cysharp.Text;
using UnityEngine;

namespace Common
{
    public class TextLocalizerAppend : TextLocalizer
    {
        [SerializeField, Tooltip("뒤에 추가로 붙일 문자열")] private string _appendEnd;
        public override void UpdateText()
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
    }
}
