using System;
using System.Windows;
using NwEspOverlay.Bootstrap;

namespace NwEspOverlay;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            var boot = new OverlayBootstrap(args);
            if (!boot.Preflight())
            {
                Console.Error.WriteLine("[nw-esp] preflight failed - attach the overlay after the game client is running.");
                return 1;
            }

            boot.Attach();
            var app = new Application();
            app.Run(boot.CreateMainWindow());
            boot.Shutdown();
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[nw-esp] fatal: {ex.Message}");
            return 2;
        }
    }
}