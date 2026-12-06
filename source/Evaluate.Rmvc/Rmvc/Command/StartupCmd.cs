using System.Threading.Tasks;
using RMVC;

namespace Evaluate.Rmvc
{
    internal sealed class StartupCmd : CommandBase<RVoid>
    {
        protected override Task<RVoid> Run()
        {
            base.TitleBannerMediator.Show();
            base.ExpressionMediator.Enable();

            return Complete();
        }
    }
}
