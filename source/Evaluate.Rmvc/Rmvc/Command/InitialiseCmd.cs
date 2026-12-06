using System.Threading.Tasks;
using RMVC;

namespace Evaluate.Rmvc
{
    internal sealed class InitialiseCmd : CommandBase<RVoid>
    {
        protected override Task<RVoid> Run()
            => Complete();
    }
}
