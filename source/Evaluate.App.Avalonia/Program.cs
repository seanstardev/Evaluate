using System;
using Avalonia;

namespace Evaluate.App.Avalonia
{
    internal static class Program
    {
        [STAThread]
        public static void Main(string[] args)
            => AppBuilder.Configure<App>().UsePlatformDetect().StartWithClassicDesktopLifetime(args);
    }
}
