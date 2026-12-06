using Newtonsoft.Json;

namespace Evaluate.App.Core
{
    internal static class ViewProtocol
    {
        internal static void Send(IViewTransport transport, string view, object? data = null)
            => transport.Send(JsonConvert.SerializeObject(new { view, data }));
    }
}
