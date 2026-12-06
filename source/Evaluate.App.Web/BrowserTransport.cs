using System;
using Evaluate.App.Core;

namespace Evaluate.App.Web
{
    internal sealed class BrowserTransport : IViewTransport
    {
        public event Action<string>? MessageReceivedEvt;

        public void Send(string json)
            => BrowserInterop.PostMessage(json);

        internal void Receive(string json)
            => MessageReceivedEvt?.Invoke(json);
    }
}
