using Evaluate.Rmvc.Shared;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using static Evaluate.Rmvc.EvaluateRmvcEnums;

namespace Evaluate.Rmvc.Rmvc.Util
{
    internal static class EvaluateRmvcHelper
    {
        // Returns only the deepest bracketed expression parts:
        public static Regex ExpressionPartRegex 
            = new Regex(@"(?<a>\([^\(]).([^\(\)])*?(?<b>.\))");

        // Available chars are 0-9, ( and ), and a subset of operators.
        public static Regex AllowedChars =
            new Regex($@"^[0-9\)\({
                EvaluateRmvcConstants.OperatorPlus}{
                EvaluateRmvcConstants.OperatorMinus}{
                EvaluateRmvcConstants.OperatorDivide}{
                EvaluateRmvcConstants.OperatorMultiply}
                ]*$");

        public static IReadOnlyList<char> OperatorChars = new List<char>()
        {
            EvaluateRmvcConstants.OperatorPlus,
            EvaluateRmvcConstants.OperatorMinus,
            EvaluateRmvcConstants.OperatorDivide,
            EvaluateRmvcConstants.OperatorMultiply
        };

        public static bool IsNumber(char val)
            => intChars.Contains(val);

        public static OperatorEnum GetOperator(char val)
        {
            var result = OperatorEnum.None;

            switch (val)
            {
                case EvaluateRmvcConstants.OperatorPlus:
                    result = OperatorEnum.Plus;
                    break;
                case EvaluateRmvcConstants.OperatorMinus:
                    result = OperatorEnum.Minus;
                    break;
                case EvaluateRmvcConstants.OperatorDivide:
                    result = OperatorEnum.Divide;
                    break;
                case EvaluateRmvcConstants.OperatorMultiply:
                    result = OperatorEnum.Multiply;
                    break;
            }
            return result;
        }

        private static List<char> intChars = new List<char>()
        {
            '1', '2' , '3' , '4' , '5' , '6' , '7' , '8' , '9'
        };

        public static string ToString(EvaluationResultDto dto)
        {
            return $"{dto.Success} > {dto.Fault} > '{dto.Fault}'";
        }
    }
}
