using System.Collections.Generic;
using static Evaluate.Rmvc.Shared.EvaluateEnums;

namespace Evaluate.Rmvc.Shared
{
    /// <summary>Immutable evaluation outcome. False means evaluation did not succeed.</summary>
    public sealed class EvaluationResultDto
    {
        public int Number { get; }
        public bool Success { get; }
        public ExpressionFaultEnum Fault { get; }
        public IReadOnlyList<EvaluationStageDto>? Stages { get; }

        public EvaluationResultDto(
            int number, 
            bool success, 
            ExpressionFaultEnum fault,
            IReadOnlyList<EvaluationStageDto>? stages = null)
        {
            Number = number;
            Success = success;
            Fault = fault;
            Stages = stages;
        }
    }
}
