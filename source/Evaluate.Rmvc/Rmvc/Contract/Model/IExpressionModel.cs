using System.Threading.Tasks;
using Evaluate.Rmvc.Shared;

namespace Evaluate.Rmvc
{
    internal interface IExpressionModel
    {
        EvaluationResultDto Evaluate(string expression, bool applyLeftToRight);
    }
}
