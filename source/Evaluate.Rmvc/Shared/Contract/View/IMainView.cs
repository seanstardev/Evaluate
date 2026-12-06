using System;
using RMVC;

namespace Evaluate.Rmvc.Shared
{
    public interface IMainView : IRContract
    {
        event Action? ReadyEvt;
        event Action? ShutdownRequestedEvt;
        void RequestShutdown();
    }
}
