using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using Evaluate.Rmvc.Shared;

namespace Evaluate.App.Core
{
    internal sealed class ResultView : IResultView
    {
        private readonly IViewTransport transport;

        internal ResultView(IViewTransport transport)
        {
            this.transport = transport
                ?? throw new ArgumentNullException(nameof(transport));
        }

        public void Show(string expression, long revision, EvaluationResultDto result)
        {
            if (expression == null)
                throw new ArgumentNullException(nameof(expression));

            if (result == null)
                throw new ArgumentNullException(nameof(result));

            ViewProtocol.Send(transport, "result", new
            {
                expression, revision, result.Number, result.Success,
                FaultReason = GetFaultReason(result),
                Stages = result.Stages?.Select(stage => new
                {
                    stage.BeforeExpression, stage.AfterExpression,
                    BeforeStart = stage.BeforeRange.X, BeforeLength = stage.BeforeRange.Y,
                    AfterStart = stage.AfterRange.X, AfterLength = stage.AfterRange.Y
                }).ToArray()
            });
        }

        private static string GetFaultReason(EvaluationResultDto result)
        {
            if (result.Success || result.Fault == EvaluateEnums.ExpressionFaultEnum.None)
                return string.Empty;

            var field = typeof(EvaluateEnums.ExpressionFaultEnum).GetField(result.Fault.ToString());

            return field?.GetCustomAttribute<DescriptionAttribute>()?.Description
                ?? result.Fault.ToString();
        }
    }
}
