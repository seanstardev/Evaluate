using System;
using Evaluate.Rmvc;
using Xunit;
using static Evaluate.Rmvc.Shared.EvaluateEnums;

namespace Evaluate.Tests
{
    // Sean wrote the original evaluator. OpenAI Codex made the subsequent parser,
    // arithmetic and validation fixes, corrected the example mode and added the
    // regression tests below. These fixes are Codex's work, not Sean's.
    public sealed class ExpressionModelTests
    {
        private readonly ExpressionModel model = new ExpressionModel();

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
            var result = model.Evaluate(expression, applyLeftToRight: true);

            Assert.Equal(expectedSuccess, result.Success);

            if (expectedNumber.HasValue)
                Assert.Equal(expectedNumber.Value, result.Number);
        }

        [Theory]
        [InlineData("0", 0, 0)]
        [InlineData("000101 + 0", 101, 101)]
        [InlineData("10 + 2", 12, 12)]
        [InlineData("1 + 3 * 4", 16, 13)]
        [InlineData("2*3*4", 24, 24)]
        [InlineData("8/4/2", 1, 1)]
        [InlineData("8/4*2", 4, 4)]
        [InlineData("((7))", 7, 7)]
        [InlineData("2*(1-3)", -4, -4)]
        [InlineData("3-(1-3)", 5, 5)]
        [InlineData("(1-4)/2", -1, -1)]
        [InlineData("(1+9)*2", 20, 20)]
        [InlineData("5/(1-3)", -2, -2)]
        [InlineData("0-2147483647-1", int.MinValue, int.MinValue)]
        [InlineData("2147483647", int.MaxValue, int.MaxValue)]
        [InlineData(" 2 + ( 3 + 1 * 2 ) * 3 ", 30, 17)]
        public void Evaluate_ValidExpression_UsesSelectedMode(string input, int sequential, int precedence)
        {
            AssertValue(input, true, sequential);
            AssertValue(input, false, precedence);
        }

        [Theory]
        [InlineData("", ExpressionFaultEnum.EmptyExpression)]
        [InlineData(" \t ", ExpressionFaultEnum.EmptyExpression)]
        [InlineData("1 2", ExpressionFaultEnum.MissingOperator)]
        [InlineData("1.5", ExpressionFaultEnum.UnrecognisedCharacter)]
        [InlineData("1,5", ExpressionFaultEnum.UnrecognisedCharacter)]
        [InlineData("a(", ExpressionFaultEnum.UnrecognisedCharacter)]
        [InlineData("1)2(3", ExpressionFaultEnum.BracketCountMismatch)]
        [InlineData("((3)", ExpressionFaultEnum.BracketCountMismatch)]
        [InlineData("1+( )", ExpressionFaultEnum.EmptyBrackets)]
        [InlineData("2(3+4)", ExpressionFaultEnum.ImpliedMultiplication)]
        [InlineData("(2)3", ExpressionFaultEnum.ImpliedMultiplication)]
        [InlineData("(2)(3)", ExpressionFaultEnum.ImpliedMultiplication)]
        [InlineData("2+-1", ExpressionFaultEnum.BackToBackOperators)]
        [InlineData("-1", ExpressionFaultEnum.OperatorPlacement)]
        [InlineData("1+", ExpressionFaultEnum.OperatorPlacement)]
        [InlineData("(1+)", ExpressionFaultEnum.OperatorPlacement)]
        [InlineData("1/0", ExpressionFaultEnum.DivisionByZero)]
        [InlineData("1/(2-2)", ExpressionFaultEnum.DivisionByZero)]
        [InlineData("2147483648", ExpressionFaultEnum.Overflow)]
        [InlineData("2147483647+1", ExpressionFaultEnum.Overflow)]
        [InlineData("65536*65536", ExpressionFaultEnum.Overflow)]
        [InlineData("0-2147483647-2", ExpressionFaultEnum.Overflow)]
        [InlineData("(0-2147483647-1)/(0-1)", ExpressionFaultEnum.Overflow)]
        public void Evaluate_InvalidExpression_ReturnsFault(string input, ExpressionFaultEnum fault)
        {
            AssertFault(input, true, fault);
            AssertFault(input, false, fault);
        }

        [Fact]
        public void Evaluate_TracksStagePositionsAfterReplacements()
        {
            var result = model.Evaluate(" (12 + (1 - 3)) * (2 + 3) ", true);

            Assert.True(result.Success);
            Assert.Equal(50, result.Number);
            Assert.NotNull(result.Stages);
            Assert.Equal(3, result.Stages.Count);

            string current = "(12+(1-3))*(2+3)";

            string[] parts =
            {
                "(1-3)",
                "(12+-2)",
                "(2+3)"
            };

            for (int i = 0; i < parts.Length; i++)
            {
                var stage = result.Stages[i];
                var before = stage.BeforeRange;
                var after = stage.AfterRange;
                string replacement = stage.AfterExpression.Substring(after.X, after.Y);

                Assert.Equal(current, stage.BeforeExpression);
                Assert.Equal(parts[i], current.Substring(before.X, before.Y));
                Assert.Equal(before.X, after.X);

                current = current.Remove(before.X, before.Y).Insert(before.X, replacement);
                Assert.Equal(current, stage.AfterExpression);
            }

            Assert.Equal("10*5", current);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Evaluate_AllSmallThreeOperandExpressions_MatchDirectArithmetic(bool sequential)
        {
            const string operators = "+-*/";

            for (int a = 0; a <= 4; a++)
            for (int b = 0; b <= 4; b++)
            for (int c = 0; c <= 4; c++)
            foreach (char first in operators)
            foreach (char second in operators)
            {
                string input = $"{a}{first}{b}{second}{c}";
                bool rightFirst = sequential == false && "+-".Contains(first) && "*/".Contains(second);

                int? expected = rightFirst
                    ? Apply(a, first, Apply(b, second, c))
                    : Apply(Apply(a, first, b), second, c);

                if (expected.HasValue)
                    AssertValue(input, sequential, expected.Value);
                else
                    AssertFault(input, sequential, ExpressionFaultEnum.DivisionByZero);
            }
        }

        private static int? Apply(int? left, char operation, int? right)
        {
            if (operation == '/' && right == 0)
                return null;

            return operation switch
            {
                '+' => left + right,
                '-' => left - right,
                '*' => left * right,
                '/' => left / right,
                _ => throw new ArgumentOutOfRangeException(nameof(operation))
            };
        }

        private void AssertValue(string input, bool sequential, int expected)
        {
            var result = model.Evaluate(input, sequential);

            Assert.True(result.Success, input);
            Assert.Equal(ExpressionFaultEnum.None, result.Fault);
            Assert.Equal(expected, result.Number);
        }

        private void AssertFault(string input, bool sequential, ExpressionFaultEnum fault)
        {
            var result = model.Evaluate(input, sequential);

            Assert.False(result.Success, input);
            Assert.Equal(fault, result.Fault);
            Assert.Null(result.Stages);
        }
    }
}
