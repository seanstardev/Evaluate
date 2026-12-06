using Evaluate.Rmvc.Rmvc.Util;
using System;
using static Evaluate.Rmvc.EvaluateRmvcEnums;

namespace Evaluate.Rmvc.Rmvc.Model.Expression
{
    /// <summary>A number or operator.</summary>
    internal interface IExpressionMember
    {
        bool IsNumber { get; }
        object RawValue { get; }
    }

    internal class NumberMember : IExpressionMember
    {
        public int Value { get; }
        public bool IsNumber { get; } = true;
        public object RawValue => Value;

        public NumberMember(string nbrAsStr)
        {
            Value = Int32.Parse(nbrAsStr);
        }
    }

    internal class OperatorMember : IExpressionMember
    {
        public OperatorEnum Value { get; }
        public bool IsNumber { get; } = false;
        public object RawValue => Value;

        public OperatorMember(char operatorAsChar)
        {
            Value = EvaluateRmvcHelper.GetOperator(operatorAsChar);
        }
    }
}
