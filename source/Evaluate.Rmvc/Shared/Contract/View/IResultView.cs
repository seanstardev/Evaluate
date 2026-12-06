using RMVC;

namespace Evaluate.Rmvc.Shared
{
    public interface IResultView : IRContract
    {
        void Show(string expression, long revision, EvaluationResultDto result);
    }
}
