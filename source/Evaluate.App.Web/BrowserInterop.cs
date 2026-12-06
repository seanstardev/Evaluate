using System.Runtime.InteropServices.JavaScript;

namespace Evaluate.App.Web
{
    // Partial is required by the JavaScript interop source generator.
    internal static partial class BrowserInterop
    {
        [JSImport("globalThis.evaluatePostMessage")]
        internal static partial void PostMessage(string json);

        [JSImport("globalThis.evaluateDiagnostic")]
        internal static partial void Diagnostic(string message);
    }
}
