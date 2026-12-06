using System;
using Evaluate.Rmvc.Shared;

namespace Evaluate.App.Core
{
    internal sealed class ExpressionView : IExpressionView
    {
        private readonly IViewTransport transport;

        public event Action<string, bool, long>? ExpressionChangedEvt;

        internal ExpressionView(IViewTransport transport)
        {
            this.transport = transport
                ?? throw new ArgumentNullException(nameof(transport));
        }

        public void Enable()
            => ViewProtocol.Send(transport, "expression");

        internal void NotifyChanged(string expression, bool applyLeftToRight, long revision)
            => ExpressionChangedEvt?.Invoke(expression, applyLeftToRight, revision);
    }
}
