using Evaluate.Rmvc.Shared;
using RMVC;

namespace Evaluate.Rmvc
{
    internal sealed class TitleBannerMediator : RMediator<ITitleBannerView>
    {
        public void Show()
            => base.WithActor(view => view.Show());

        protected override void ActorAttached(ITitleBannerView actor) { }

        protected override void ActorDetached(ITitleBannerView actor) { }
    }
}
