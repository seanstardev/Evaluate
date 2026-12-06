using System.Threading.Tasks;
using RMVC;

namespace Evaluate.Rmvc
{
    internal sealed class ShutdownCmd : CommandBase<RVoid>
    {
        protected override async Task<RVoid> Run()
        {
            await base.Shutdown(5000);

            return await Complete();
        }
    }
}
