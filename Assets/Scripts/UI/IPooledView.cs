using System;

namespace Verity.UI
{
    public interface IPooledView
    {
        event Action<IPooledView> Released;

        void Hide();
    }
}
