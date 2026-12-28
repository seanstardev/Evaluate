using System.ComponentModel;

namespace Evaluate.Rmvc.Shared
{
    public static class EvaluateEnums
    {
        public enum ExpressionFaultEnum
        {
            [Description("None")]
            None,

            [Description("Unknown")]
            Unknown,

            [Description("Bracket count mismatch: opening bracket count must match closing bracket count")]
            BracketCountMismatch,

            [Description("Use * for multiplication next to brackets")]
            ImpliedMultiplication,

            [Description("Back to back operators")]
            BackToBackOperators,

            [Description("One or more unrecognised characters")]
            UnrecognisedCharacter,

            [Description("One or more operators are incorrectly placed")]
            OperatorPlacement,

            [Description("Empty brackets")]
            EmptyBrackets,

            [Description("Enter an expression")]
            EmptyExpression,

            [Description("Use an operator between numbers")]
            MissingOperator,

            [Description("Cannot divide by zero")]
            DivisionByZero,

            [Description("Number or result outside the 32-bit integer range")]
            Overflow,
        }
    }
}
