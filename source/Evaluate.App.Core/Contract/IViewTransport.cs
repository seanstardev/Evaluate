using System;

namespace Evaluate.App.Core
{
    /// <summary>Borrowed host transport; the host owns dispatch and document isolation.</summary>
    public interface IViewTransport
    {
        event Action<string>? MessageReceivedEvt;
        void Send(string json);
    }
}
