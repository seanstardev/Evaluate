using Evaluate.Rmvc.Shared;
using RMVC;

namespace Evaluate.Rmvc
{
    internal sealed class ResultMediator : RMediator<IResultView>
    {
        public void Show(string expression, long revision, EvaluationResultDto result)
            => base.WithActor(view => view.Show(expression, revision, result));

        protected override void ActorAttached(IResultView actor) { }

        protected override void ActorDetached(IResultView actor) { }
    }
}
