using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using Evaluate.App.Core;

namespace Evaluate.App.Avalonia
{
    internal sealed class WebViewTransport : IViewTransport, IDisposable
    {
        private readonly NativeWebView browser;
        private readonly Uri entry;
        private readonly Action<string> reportFailure;
        private bool disposed;

        public event Action<string>? MessageReceivedEvt;

        internal WebViewTransport(NativeWebView browser, Uri entry, Action<string> reportFailure)
        {
            this.browser = browser
                ?? throw new ArgumentNullException(nameof(browser));

            this.entry = entry
                ?? throw new ArgumentNullException(nameof(entry));

            this.reportFailure = reportFailure
                ?? throw new ArgumentNullException(nameof(reportFailure));

            browser.WebMessageReceived += OnMessage;
            browser.NavigationStarted += OnNavigation;
        }

        public void Send(string json)
            => Dispatcher.UIThread.Post(() => _ = Deliver(json));

        public void Dispose()
        {
            disposed = true;
            browser.WebMessageReceived -= OnMessage;
            browser.NavigationStarted -= OnNavigation;
        }

        private void OnMessage(object? sender, WebMessageReceivedEventArgs args)
        {
            if (disposed || browser.Source != entry || args.Body == null)
                return;

            try
            {
                MessageReceivedEvt?.Invoke(args.Body);
            }
            catch (Exception error)
            {
                reportFailure(error.Message);
            }
        }

        private void OnNavigation(object? sender, WebViewNavigationStartingEventArgs args)
        {
            if (args.Request != entry)
                args.Cancel = true;
        }

        private async Task Deliver(string json)
        {
            if (disposed)
                return;

            try
            {
                await browser.InvokeScript("globalThis.evaluateReceive(" + json + ")");
            }
            catch (Exception error)
            {
                reportFailure(error.Message);
            }
        }
    }
}
