// using System;
// using System.Collections;
// using System.Collections.Generic;
// using TMPro;
// using UnityEngine;
//
// //각 hud를 관리하는 매니저 급 클레스로 격상 시켜야 할듯?
// //각 hud의 연출을 실행 시키는 클래스로 수정 필요.
// public class UILobbyHud : MonoBehaviour
// {
//     #region field - serialized
//
//     [SerializeField]
//     private GameObject goHudRoot;
//     #endregion
//
//
//     #region field - normal
//
//     private List<LobbyHudBase> _hudList = new List<LobbyHudBase>();
//     #endregion
//
//
//     #region public
//
//     public IEnumerator ShowRewardSequence()
//     {
//         bool isNeedSequence = false;
//
//         foreach (var hud in _hudList)
//         {
//             if (hud.IsNeedSequence())
//             {
//                 isNeedSequence = true;
//                 yield return StartCoroutine(hud.ShowRewardSequence());
//             }
//         }
//
//         if (isNeedSequence)
//         {
//             yield return new WaitForSecondsRealtime(1.0f);
//         }
//     }
//
//     public T GetHud<T>() where T : LobbyHudBase
//     {
//         for (var i = 0; i < _hudList.Count; i++)
//         {
//             if (_hudList[i] is T hud)
//             {
//                 return hud;
//             }
//         }
//
//         return null;
//     }
//     #endregion
//
//
//     #region protected
//
//     #endregion
//
//
//     #region private
//
//     #endregion
//
//
//     #region lifecycle
//
//     private void Start()
//     {
//         _hudList.AddRange(goHudRoot.GetComponents<LobbyHudBase>());
//         _hudList.Sort((a, b) => a.Order.CompareTo(b.Order));
//     }
//
//     #endregion
// }
