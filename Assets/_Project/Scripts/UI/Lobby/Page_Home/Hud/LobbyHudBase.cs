using System.Threading;
using UnityEngine;

namespace WholeMart.UI
{
    public class LobbyHudBase : MonoBehaviour
    {
        public virtual bool IsNeedToShowEnterFlow()
        {
            return false;
        }

        public virtual Awaitable ShowEnterFlow(CancellationToken ctx)
        {
            return Awaitable.NextFrameAsync();
        }
    }
}
