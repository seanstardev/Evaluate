using Evaluate.Rmvc.Rmvc.Model.Expression;
using Evaluate.Rmvc.Rmvc.Util;
using Evaluate.Rmvc.Shared;
using RMVC;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using static Evaluate.Rmvc.EvaluateRmvcEnums;
using static Evaluate.Rmvc.Shared.EvaluateEnums;

namespace Evaluate.Rmvc
{
    /// <summary>Owns expression evaluation.</summary>
    internal sealed class ExpressionModel : RModel, IExpressionModel
    {
       
        /// <summary>Returns the success or fail with the result.Additionally provides fault information or successful result breakdown in stages.</summary>
        public EvaluationResultDto Evaluate(string expression, bool applyLeftToRight)
        {
            if (expression == null)
                throw new ArgumentNullException(nameof(expression));

            // Remove all whitespace.
            expression = expression.Trim();
            expression = Regex.Replace(expression, @"\s+", "");

            // High level bracket miscount check.
            int bracketOpenCount = expression.Count(f => f == '(');
            int bracketCloseCount = expression.Count(f => f == ')');

            if (bracketCloseCount != bracketOpenCount)
                return GetResultFault(ExpressionFaultEnum.BracketCountMismatch);
            
            // Unupported implied multiplication check.
            if (expression.Contains(")("))
                return GetResultFault(ExpressionFaultEnum.ImpliedMultiplication);

            // Only allow numbers, limited operators and round brackets.
            if (EvaluateRmvcHelper.AllowedChars.Match(expression).Success == false)
                return GetResultFault(ExpressionFaultEnum.UnrecognisedCharacter);

            // Do not allow consecutive operators.
            for (int i = 0; i < expression.Length - 1; i++)
            {
                char c = expression[i];
                if (EvaluateRmvcHelper.OperatorChars.Contains(c))
                {
                    char c2 = expression[i + 1];
                    if (EvaluateRmvcHelper.OperatorChars.Contains(c2))
                        return GetResultFault(ExpressionFaultEnum.BackToBackOperators);
                }
            }

            // There must be content between parentheses.
            if (expression.Contains("()"))
                GetResultFault(ExpressionFaultEnum.EmptyBrackets);

            // Operators must be in sensible places.
            foreach (var c in EvaluateRmvcHelper.OperatorChars)
            {
                if (expression.StartsWith(c + "") || expression.EndsWith(c + ""))
                    return GetResultFault(ExpressionFaultEnum.OperatorPlacement);
                
                if (expression.Contains(c + ")") || expression.Contains("(" + c))
                    return GetResultFault(ExpressionFaultEnum.OperatorPlacement);
            }


            // THE TEST:
            // 4 + (12 / (1 * 2)+(9-5*88+9))
            // (9-5*88+9)

            var result = Calculate(expression, applyLeftToRight, out var stages);

            return GetResultOk(result, stages);
        }

        /// <summary>Calculate the sum from the normalised expression.</summary>
        public static int Calculate(string expression, bool applyLeftToRight, out List<EvaluationStageDto> stages)
        {
            // Only perform one match at a time, updating expression in the process.
            // Makes it easy to keep track of indexes at the price of optimisation.
            Match? match = EvaluateRmvcHelper.ExpressionPartRegex.Match(expression);

            stages = new List<EvaluationStageDto>();

            while (match != null && match.Length > 0)
            {
                // Calculate the sum of the lowest remaining level of bracketed content.
                var sumStr = CalculatePart(match.ToString(), applyLeftToRight).ToString();

                string beforeExpression = expression;

                // Replace the bracketed content with its sum.
                expression = Replace(
                    expression, 
                    match.Index, 
                    match.Length, 
                    sumStr);

                // Used for showing working in the APP UI.
                stages.Add(new EvaluationStageDto(
                    beforeExpression, 
                    expression, 
                    new Point(match.Index, match.Length), 
                    new Point(match.Index, sumStr.Length)));

                // Look for next lowest level bracketed part and repeat while() cycle.
                match = EvaluateRmvcHelper.ExpressionPartRegex.Match(expression);
            }

            // No more brackets to contend with at this stage. Calculate final result.
            var result = CalculatePart(expression, applyLeftToRight);

            return result;
        }

        /// <summary>Calculates expression parts that do not contain nested expression parts (bracketed).</summary>
        private static int CalculatePart(string expressionPart, bool applyLeftToRight)
        {
            expressionPart = expressionPart.Replace("(", "").Replace(")", "");

            List<IExpressionMember> members = new List<IExpressionMember>();

            string runningNbrAsStr = "";

            // Build the number one character at a time for cases where there are multiple digits.
            foreach (var c in expressionPart)
            {
                if (EvaluateRmvcHelper.IsNumber(c))
                {
                    runningNbrAsStr += c;
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(runningNbrAsStr) == false)
                        members.Add(new NumberMember(runningNbrAsStr));

                    members.Add(new OperatorMember(c));

                    runningNbrAsStr = "";
                }
            }

            if (string.IsNullOrWhiteSpace(runningNbrAsStr) == false)
                members.Add(new NumberMember(runningNbrAsStr));

            if (applyLeftToRight == false)
            {
                // Multiply or divide values. Members list operators will only contain + and - after this procees.
                ApplyBodmasMultiplicationAndDivision(members);
            }

            int? precedingNumber = null;
            OperatorEnum precedingOperator = OperatorEnum.None;

            foreach (var m in members)
            {
                if (m.IsNumber) 
                {
                    var numberMember = (NumberMember)m;

                    if (precedingOperator != OperatorEnum.None)
                    {
                        switch (precedingOperator)
                        {
                            case OperatorEnum.Plus:
                                precedingNumber = precedingNumber + numberMember.Value;
                                break;
                            case OperatorEnum.Minus:
                                precedingNumber = precedingNumber - numberMember.Value;
                                break;
                            default:
                                throw new Exception("Only + and - operators should be in the members list.");
                            case OperatorEnum.Multiply:
                                precedingNumber = precedingNumber * numberMember.Value;
                                break;
                            case OperatorEnum.Divide:
                                precedingNumber = precedingNumber / numberMember.Value;
                                break;
                        }
                    }
                    else 
                        precedingNumber = numberMember.Value;
                }
                else
                {
                    precedingOperator = ((OperatorMember)m).Value;
                }
            }

            return precedingNumber ?? 0;
        }

        /// <summary>Apply multiplications and divisions starting with number pairs + operator from right to left.</summary>
        private static void ApplyBodmasMultiplicationAndDivision(List<IExpressionMember> members)
        {
            int? futureNbr = null;
            OperatorEnum futureOp = OperatorEnum.None;

            for (int i = members.Count - 1; i > -1; i--)
            {
                var mbr = members[i];

                if (mbr.IsNumber)
                {
                    var nbr = ((NumberMember)mbr).Value;

                    if (futureNbr != null && (futureOp == OperatorEnum.Divide || futureOp == OperatorEnum.Multiply))
                    {
                        int sum;

                        if (futureOp == OperatorEnum.Divide)
                            sum = nbr / (int)futureNbr;
                        else
                            sum = nbr * (int)futureNbr;

                        members.RemoveAt(i);
                        members.RemoveAt(i);
                        members.RemoveAt(i);
                        members.Insert(i, new NumberMember(sum.ToString()));
                    }

                    futureNbr = nbr;
                }
                else
                {
                    futureOp = ((OperatorMember)mbr).Value;
                }
            }
        }

        /// <summary>Replace a bracketed expression part with its sum.</summary>
        private static string Replace(
            string text,
            int start,
            int count,
            string replacement)
            => text.Substring(0, start) 
                + replacement
                + text.Substring(start + count);

        private EvaluationResultDto GetResultOk(
            int sum,
            List<EvaluationStageDto> stages)
            => new EvaluationResultDto(
                sum,
                true,
                ExpressionFaultEnum.None,
                stages);

        private EvaluationResultDto GetResultFault(ExpressionFaultEnum fault)
            => new EvaluationResultDto(0, false, fault);
    }
}
