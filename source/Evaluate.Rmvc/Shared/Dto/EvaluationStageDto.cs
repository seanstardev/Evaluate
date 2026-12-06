using System.Drawing;

namespace Evaluate.Rmvc.Shared
{
    /// <summary>Each stage shows how a part of an expression changed during the evaluation process.</summary>
    public class EvaluationStageDto
    {
        public string BeforeExpression { get; }
        public string AfterExpression { get; }
        public Point BeforeRange { get; }
        public Point AfterRange { get; }
        public EvaluationStageDto(
            string beforeExpression, 
            string afterExpression,
            Point beforeRange,
            Point afterRange)
        {
            BeforeExpression = beforeExpression;
            AfterExpression = afterExpression;
            BeforeRange = beforeRange;
            AfterRange = afterRange;
        }
    }
}
