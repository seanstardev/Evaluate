using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using Evaluate.Rmvc.Shared;
using RMVC;
using static Evaluate.Rmvc.Shared.EvaluateEnums;

namespace Evaluate.Rmvc
{
    /// <summary>Evaluates whole-number expressions with optional multiplication and division precedence.</summary>
    internal sealed class ExpressionModel : RModel, IExpressionModel
    {
        public EvaluationResultDto Evaluate(string expression, bool applyLeftToRight)
        {
            if (expression == null)
                throw new ArgumentNullException(nameof(expression));

            var values = new Stack<int>();
            var operators = new Stack<char>();
            var groups = new Stack<int>();
            var stages = new List<EvaluationStageDto>();
            var display = new StringBuilder(expression.Length);

            // Keep the original input for token boundaries. Only the stage display omits whitespace.
            foreach (char character in expression)
            {
                if (char.IsWhiteSpace(character) == false)
                    display.Append(character);
            }

            int position = 0;
            bool needsValue = true;
            char previous = '\0';

            for (int i = 0; i < expression.Length; i++)
            {
                char token = expression[i];
                if (char.IsWhiteSpace(token))
                    continue;

                if (IsDigit(token))
                {
                    if (needsValue == false)
                    {
                        if (previous == ')')
                            return Fail(ExpressionFaultEnum.ImpliedMultiplication);

                        return Fail(ExpressionFaultEnum.MissingOperator);
                    }

                    int start = i;
                    long number = 0;

                    do
                    {
                        number = number * 10 + (expression[i] - '0');
                        if (number > int.MaxValue)
                            return Fail(ExpressionFaultEnum.Overflow);

                        i++;
                    }
                    while (i < expression.Length && IsDigit(expression[i]));

                    values.Push((int)number);
                    position += i - start;
                    i--;
                    needsValue = false;
                }
                else if (token == '(')
                {
                    if (needsValue == false)
                        return Fail(ExpressionFaultEnum.ImpliedMultiplication);

                    operators.Push(token);
                    groups.Push(position);
                    position++;
                }
                else if (token == ')')
                {
                    if (groups.Count == 0)
                        return Fail(ExpressionFaultEnum.BracketCountMismatch);

                    if (previous == '(')
                        return Fail(ExpressionFaultEnum.EmptyBrackets);

                    if (needsValue)
                        return Fail(ExpressionFaultEnum.OperatorPlacement);

                    var fault = Reduce(values, operators, 0);
                    if (fault != ExpressionFaultEnum.None)
                        return Fail(fault);

                    operators.Pop();

                    // Keep signed intermediate values on the stack. Never parse the displayed stages.
                    int start = groups.Pop();
                    int length = position - start + 1;
                    string replacement = values.Peek().ToString(CultureInfo.InvariantCulture);
                    string before = display.ToString();

                    display.Remove(start, length).Insert(start, replacement);

                    stages.Add(new EvaluationStageDto(
                        before,
                        display.ToString(),
                        new Point(start, length),
                        new Point(start, replacement.Length)));

                    position = start + replacement.Length;
                }
                else if (IsOperator(token))
                {
                    if (needsValue)
                    {
                        if (IsOperator(previous))
                            return Fail(ExpressionFaultEnum.BackToBackOperators);

                        return Fail(ExpressionFaultEnum.OperatorPlacement);
                    }

                    // Equal precedence reduces immediately, so division and subtraction associate left.
                    int priority = applyLeftToRight
                        ? 1
                        : Priority(token);

                    var fault = Reduce(values, operators, priority);
                    if (fault != ExpressionFaultEnum.None)
                        return Fail(fault);

                    operators.Push(token);
                    position++;
                    needsValue = true;
                }
                else
                    return Fail(ExpressionFaultEnum.UnrecognisedCharacter);

                previous = token;
            }

            if (groups.Count != 0)
                return Fail(ExpressionFaultEnum.BracketCountMismatch);

            if (previous == '\0')
                return Fail(ExpressionFaultEnum.EmptyExpression);

            if (needsValue)
                return Fail(ExpressionFaultEnum.OperatorPlacement);

            var finalFault = Reduce(values, operators, 0);
            if (finalFault != ExpressionFaultEnum.None)
                return Fail(finalFault);

            return new EvaluationResultDto(values.Pop(), true, ExpressionFaultEnum.None, stages.AsReadOnly());
        }

        private static bool IsDigit(char token)
            => token >= '0' && token <= '9';

        private static bool IsOperator(char token)
            => token == '+' || token == '-' || token == '*' || token == '/';

        private static int Priority(char token)
            => token == '*' || token == '/'
                ? 2
                : 1;

        private static ExpressionFaultEnum Reduce(Stack<int> values, Stack<char> operators, int minimumPriority)
        {
            while (operators.Count > 0 && operators.Peek() != '(' && Priority(operators.Peek()) >= minimumPriority)
            {
                // Widen before operating so even int.MinValue / -1 is a normal range check.
                long right = values.Pop();
                long left = values.Pop();
                long result;

                switch (operators.Pop())
                {
                    case '+':
                        result = left + right;
                        break;
                    case '-':
                        result = left - right;
                        break;
                    case '*':
                        result = left * right;
                        break;
                    case '/':
                        if (right == 0)
                            return ExpressionFaultEnum.DivisionByZero;

                        result = left / right;
                        break;
                    default:
                        throw new InvalidOperationException(
                            "Unknown operator on the evaluation stack.");
                }

                if (result < int.MinValue || result > int.MaxValue)
                    return ExpressionFaultEnum.Overflow;

                values.Push((int)result);
            }

            return ExpressionFaultEnum.None;
        }

        private static EvaluationResultDto Fail(ExpressionFaultEnum fault)
            => new EvaluationResultDto(0, false, fault);
    }
}
