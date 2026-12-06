using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Threading;
using Evaluate.App.Core;
using Evaluate.Rmvc.Shared;
using RMVC;

namespace Evaluate.App.Avalonia
{
    /// <summary>Windows shell. Owns the WebView, composition and native close lifetime.</summary>
    internal sealed class MainWindow : Window, IRShell
    {
        private readonly NativeWebView browser = new NativeWebView();

        private readonly TaskCompletionSource started = new TaskCompletionSource(
            TaskCreationOptions.RunContinuationsAsynchronously);

        private MainView? main;
        private WebViewTransport? transport;
        private bool created;
        private bool stopped;
        private bool closing;

        public MainWindow()
        {
            Title = "Evaluate";

            using (var iconStream = AssetLoader.Open(new Uri("avares://Evaluate.App.Avalonia/Brand/sony-s.ico")))
                Icon = new WindowIcon(iconStream);

            Width = 900;
            Height = 760;
            MinWidth = 420;
            MinHeight = 600;
            Content = browser;
            Opened += OnOpened;
            Closing += OnClosing;
        }

        public void HandleStateChanged(RApplicationState state, string? message = null)
        {
            if (state == RApplicationState.Running)
                started.TrySetResult();

            if (state == RApplicationState.Failed)
            {
                string detail = message
                    ?? "The application could not complete its operation.";

                started.TrySetException(new InvalidOperationException(detail));
                Dispatcher.UIThread.Post(() => ShowFailure(detail));
            }

            if (state == RApplicationState.Stopped)
            {
                Dispatcher.UIThread.Post(() =>
                {
                    stopped = true;
                    Close();
                });
            }
        }

        public bool ShowMessageBox(string title, string message, bool isYesNo = false)
            => throw new NotSupportedException(
                "This shell uses inline presentation rather than synchronous dialogs.");

        private async void OnOpened(object? sender, EventArgs args)
        {
            try
            {
                var entry = WebAssetLoader.EntryPoint(Path.Combine(AppContext.BaseDirectory, "Web"));

                transport = new WebViewTransport(browser, entry, ShowFailure);
                main = new MainView(transport);

                RFacade.Create<Evaluate.Rmvc.Facade>(this);
                
                created = true;

                await started.Task;

                RFacade.RegisterActor<Evaluate.Rmvc.Facade, IMainView>(main);
                RFacade.RegisterActor<Evaluate.Rmvc.Facade, ITitleBanner>(main.TitleBanner);
                RFacade.RegisterActor<Evaluate.Rmvc.Facade, IExpressionView>(main.ExpressionView);
                RFacade.RegisterActor<Evaluate.Rmvc.Facade, IResultView>(main.ResultView);
                browser.Source = entry;
            }
            catch (Exception error)
            {
                ShowFailure(error.Message);
            }
        }

        private void OnClosing(object? sender, WindowClosingEventArgs args)
        {
            if (stopped || created == false)
            {
                main?.Dispose();
                transport?.Dispose();

                return;
            }

            args.Cancel = true;

            if (closing)
                return;

            closing = true;
            _ = Stop();
        }

        private async Task Stop()
        {
            try
            {
                await RFacade.Shutdown(5000);

                stopped = true;
                Close();
            }
            catch (Exception error)
            {
                closing = false;
                ShowFailure(error.Message);
            }
        }

        private void ShowFailure(string message)
        {
            Title = "Evaluate — " + message;
        }
    }
}
