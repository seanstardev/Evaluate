using Evaluate.Rmvc.Shared;
using RMVC;

namespace Evaluate.Rmvc
{
    internal sealed class MainMediator : RMediator<IMainView>
    {
        protected override void ActorAttached(IMainView actor)
        {
            actor.ReadyEvt += OnReady;
            actor.ShutdownRequestedEvt += OnShutdown;
        }

        protected override void ActorDetached(IMainView actor)
        {
            actor.ReadyEvt -= OnReady;
            actor.ShutdownRequestedEvt -= OnShutdown;
        }

        private void OnReady()
            => base.Execute(new StartupCmd());

        private void OnShutdown()
            => base.Execute(new ShutdownCmd());
    }
}
