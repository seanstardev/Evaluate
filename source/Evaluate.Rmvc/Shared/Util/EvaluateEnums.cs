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
            
            [Description("Implied multiplication is not supported. Use '*' between an opening and closed bracket")]
            ImpliedMultiplication,
            
            [Description("Back to back operators")]
            BackToBackOperators,

            [Description("One or more unrecognised characters")]
            UnrecognisedCharacter,

            [Description("One or more operators are incorrectly placed")]
            OperatorPlacement,

            [Description("Empty brackets")]
            EmptyBrackets,
        }
    }
}
