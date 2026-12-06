using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Evaluate.Rmvc.Rmvc.Util;
using RMVC;

namespace Evaluate.Rmvc
{
    /// <summary>Evaluates one input revision and forwards its outcome for presentation.</summary>
    internal sealed class EvaluateExpressionCmd : CommandBase<RVoid>
    {
        private readonly string expression;
        private readonly bool applyLeftToRight;
        private readonly long revision;

        public EvaluateExpressionCmd(string expression, bool applyLeftToRight, long revision)
        {
            this.expression = expression
                ?? throw new ArgumentNullException(nameof(expression));

            this.applyLeftToRight = applyLeftToRight;
            this.revision = revision;
        }

        protected override async Task<RVoid> Run()
        {
            var result = base.ExpressionModel.Evaluate(expression, applyLeftToRight);

            if (base.ErrorOrAbort)
                return await Complete();

            base.ResultMediator.Show(expression, revision, result);

            return await Complete();
        }
    }
}
