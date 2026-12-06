using System;
using RMVC;

namespace Evaluate.Rmvc.Shared
{
    public interface IExpressionView : IRContract
    {
        event Action<string, bool, long>? ExpressionChangedEvt;
        void Enable();
    }
}
