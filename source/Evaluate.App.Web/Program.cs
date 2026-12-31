using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Evaluate.App.Core;
using Evaluate.Rmvc.Shared;
using RMVC;

namespace Evaluate.App.Web
{
    [SupportedOSPlatform("browser")]
    internal static partial class Program
    {
        private static readonly BrowserTransport transport = new BrowserTransport();
        private static MainView? main;
        private static bool stopping;

        public static async Task Main()
        {
            var shell = new BrowserShell();

            main = new MainView(transport);
            RFacade.Create<Evaluate.Rmvc.Facade>(shell);

            await shell.Started;

            RFacade.RegisterActor<Evaluate.Rmvc.Facade, IMainView>(main);
            RFacade.RegisterActor<Evaluate.Rmvc.Facade, ITitleBannerView>(main.TitleBanner);
            RFacade.RegisterActor<Evaluate.Rmvc.Facade, IExpressionView>(main.ExpressionView);
            RFacade.RegisterActor<Evaluate.Rmvc.Facade, IResultView>(main.ResultView);
        }

        [JSExport]
        internal static void Receive(string json)
        {
            if (stopping == false)
                transport.Receive(json);
        }

        [JSExport]
        internal static async Task Shutdown()
        {
            if (stopping)
                return;

            stopping = true;

            await RFacade.Shutdown(2000);

            main?.Dispose();
        }
    }
}
