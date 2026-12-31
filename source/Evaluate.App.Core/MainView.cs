using System;
using Evaluate.Rmvc.Shared;
using Newtonsoft.Json.Linq;

namespace Evaluate.App.Core
{
    /// <summary>Owns presentation composition and its borrowed transport subscription.</summary>
    public sealed class MainView : IMainView, IDisposable
    {
        private readonly IViewTransport transport;
        private readonly ExpressionView expression;
        private long revision;
        private bool ready;
        private bool disposed;

        public ITitleBannerView TitleBanner { get; }
        public IExpressionView ExpressionView { get; }
        public IResultView ResultView { get; }

        public event Action? ReadyEvt;
        public event Action? ShutdownRequestedEvt;

        public MainView(IViewTransport transport)
        {
            this.transport = transport
                ?? throw new ArgumentNullException(nameof(transport));

            TitleBanner = new TitleBannerView(transport);
            expression = new ExpressionView(transport);
            ExpressionView = expression;
            ResultView = new ResultView(transport);
            transport.MessageReceivedEvt += Receive;
        }

        public void RequestShutdown()
        {
            if (disposed == false)
                ShutdownRequestedEvt?.Invoke();
        }

        public void Dispose()
        {
            disposed = true;
            transport.MessageReceivedEvt -= Receive;
        }

        private void Receive(string json)
        {
            if (disposed)
                return;

            var message = JObject.Parse(json);
            string? intent = message.Value<string>("event");

            if (intent == "ready" && ready == false)
            {
                ready = true;
                ReadyEvt?.Invoke();
            }
            else if (intent == "expression" && ready)
            {
                if (message["expression"]?.Type != JTokenType.String
                    || message["revision"]?.Type != JTokenType.Integer
                    || message["applyLeftToRight"]?.Type != JTokenType.Boolean)
                {
                    throw new ArgumentException(
                        "An expression event requires text, an integer revision and a Boolean parsing choice.", nameof(json));
                }

                long next = message.Value<long>("revision");

                if (next <= revision || next > 9007199254740991L)
                    return;

                revision = next;

                string text = message.Value<string>("expression")
                    ?? throw new ArgumentException(
                        "Expression text cannot be null.", nameof(json));

                expression.NotifyChanged(text, message.Value<bool>("applyLeftToRight"), next);
            }
        }
    }
}
