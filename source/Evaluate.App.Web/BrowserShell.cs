using System;
using System.Threading.Tasks;
using RMVC;

namespace Evaluate.App.Web
{
    internal sealed class BrowserShell : IRShell
    {
        private readonly TaskCompletionSource started = new TaskCompletionSource(
            TaskCreationOptions.RunContinuationsAsynchronously);

        internal Task Started
            => started.Task;

        public void HandleStateChanged(RApplicationState state, string? message = null)
        {
            if (state == RApplicationState.Running)
                started.TrySetResult();

            if (state == RApplicationState.Failed)
            {
                string detail = message
                    ?? "The application could not complete its operation.";

                started.TrySetException(new InvalidOperationException(detail));
                BrowserInterop.Diagnostic(detail);
            }
        }

        public bool ShowMessageBox(string title, string message, bool isYesNo = false)
            => throw new NotSupportedException(
                "This shell uses inline presentation rather than synchronous dialogs.");
    }
}
