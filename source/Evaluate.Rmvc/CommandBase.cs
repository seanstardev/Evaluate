using RMVC;

namespace Evaluate.Rmvc
{
    /// <summary>The small typed vocabulary shared by application commands.</summary>
    internal abstract class CommandBase<TResult> : RCommand<TResult>
    {
        protected ExpressionModel ExpressionModel
            => base.Model<ExpressionModel>();

        protected TitleBannerMediator TitleBannerMediator
            => base.Mediator<TitleBannerMediator>();

        protected ExpressionMediator ExpressionMediator
            => base.Mediator<ExpressionMediator>();

        protected ResultMediator ResultMediator
            => base.Mediator<ResultMediator>();
    }
}
