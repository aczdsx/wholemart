using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WholeMart.InGame.Tutorial
{
    public class TutorialDialog : MonoBehaviour
    {
        [SerializeField] protected TMP_Text dialogText;
        [SerializeField] protected GameObject button;
        [SerializeField] protected Transform bottomArrow;
        [SerializeField] protected Transform topArrow;

        public void SetSimpleDialog(Vector2 position, string text, Transform arrowTarget = null, bool isTopArrow = false, bool isBottomArrow = false)
        {
            if (arrowTarget != null)
            {
                bottomArrow.gameObject.SetActive(isBottomArrow);
                if (isBottomArrow)
                {
                    var pos = bottomArrow.position;
                    pos.x = arrowTarget.position.x;
                    bottomArrow.position = pos;
                }
                topArrow.gameObject.SetActive(isTopArrow);
                if (isTopArrow)
                {
                    var pos = topArrow.position;
                    pos.x = arrowTarget.position.x;
                    topArrow.position = pos;
                }
            }
            transform.position = position;
            dialogText.SetText(text);
            SoundManager.PlaySFX("sfx_show_tutorial");
        }

        public void SetActiveButton(bool active)
        {
            button.SetActive(active);
        }
    }
}
