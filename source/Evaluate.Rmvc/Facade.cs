using RMVC;

namespace Evaluate.Rmvc
{
    /// <summary>Registers the evaluation capability and its presentation boundaries.</summary>
    public sealed class Facade : RFacade
    {
        protected override IRModel[] RegisterModels()
            =>
            [
                new ExpressionModel()
            ];

        protected override RMediator[] RegisterMediators()
            =>
            [
                new MainMediator(),
                new TitleBannerMediator(),
                new ExpressionMediator(),
                new ResultMediator()
            ];

        protected override RCommandBase CreateInitialiseCommand(IRInitialisation? initialisation)
            => new InitialiseCmd();
    }
}
