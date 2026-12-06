using Evaluate.Rmvc.Shared;
using RMVC;

namespace Evaluate.Rmvc
{
    internal sealed class ExpressionMediator : RMediator<IExpressionView>
    {
        public void Enable()
            => base.WithActor(view => view.Enable());

        protected override void ActorAttached(IExpressionView actor)
            => actor.ExpressionChangedEvt += OnChanged;

        protected override void ActorDetached(IExpressionView actor)
            => actor.ExpressionChangedEvt -= OnChanged;

        private void OnChanged(string expression, bool applyLeftToRight, long revision)
            => base.Execute(new EvaluateExpressionCmd(expression, applyLeftToRight, revision));
    }
}
