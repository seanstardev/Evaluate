using Evaluate.Rmvc;
using Xunit;

namespace Evaluate.Tests
{
    public sealed class ExpressionModelTests
    {
        [Theory]
        [InlineData("1 + 3", true, 4)]
        [InlineData("(1 + 3) * 2", true, 8)]
        [InlineData("(4 / 2) + 6", true, 8)]
        [InlineData("4 + (12 / (1 * 2))", true, 10)]
        [InlineData("(1 + (12 * 2)", false, null)]
        public void Evaluate_AssignmentExample_ReturnsExpectedOutcome(
            string expression,
            bool expectedSuccess,
            int? expectedNumber)
        {
            var model = new ExpressionModel();

            // Apply left to right:
            var result = model.Evaluate(expression, false);

            Assert.Equal(expectedSuccess, result.Success);

            // The assignment gives no numeric result for the invalid expression.
            if (expectedNumber.HasValue)
                Assert.Equal(expectedNumber.Value, result.Number);
        }

        // TODO: Fiully meet brief with exact: bool evaluate(string expression, out int result)

        // TODO: Test very big numbers (int may run out of gas).

        // TODO: Check that a single number in brackets is correctly used in evaluation.

        // TODO: Ensure that numbers in raw expression input are split by acceptable operators ar a bracket.

        // TODO: Left to right expression parsing * alternative.

        // TODO: Test Fault enums. Investigate other fault types that may be needed.
        // Faults:
        // - None,
        // - Unknown,
        // - BracketCountMismatch,
        // - ImpliedMultiplication,
        // - BackToBackOperators,
        // - UnrecognisedCharacter,
        // - OperatorPlacement,
        // - EmptyBrackets,
    }
}
