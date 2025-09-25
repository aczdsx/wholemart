using System.Collections.Generic;
using RabbitDog.UIExtensions;

namespace WholeMart.Common
{
    public class BMButton : RDButton
    {
        private List<SimpleSwapper> _swappers = new List<SimpleSwapper>();
        
        protected override void Awake()
        {
            base.Awake();
            _swappers.AddRange(GetComponentsInChildren<SimpleSwapper>(true));
        }

        public override void SetClickDisabled(bool disabled)
        {
            base.SetClickDisabled(disabled);
            foreach (var swapper in _swappers)
            {
                swapper.Swap(disabled ? SimpleSwapType.Disabled : SimpleSwapType.Normal);
            }
        }
    }
}
