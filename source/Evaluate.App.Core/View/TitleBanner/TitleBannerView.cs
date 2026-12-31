using System;
using Evaluate.Rmvc.Shared;

namespace Evaluate.App.Core
{
    internal sealed class TitleBannerView : ITitleBannerView
    {
        private readonly IViewTransport transport;

        internal TitleBannerView(IViewTransport transport)
        {
            this.transport = transport
                ?? throw new ArgumentNullException(nameof(transport));
        }

        public void Show()
            => ViewProtocol.Send(transport, "banner");
    }
}
