using Evaluate.Rmvc.Shared;
using RMVC;

namespace Evaluate.Rmvc
{
    internal sealed class TitleBannerMediator : RMediator<ITitleBanner>
    {
        public void Show()
            => base.WithActor(view => view.Show());

        protected override void ActorAttached(ITitleBanner actor) { }

        protected override void ActorDetached(ITitleBanner actor) { }
    }
}
