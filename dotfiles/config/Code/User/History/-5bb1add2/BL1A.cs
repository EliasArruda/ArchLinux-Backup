using Microsoft.Maui.Hosting;
using Platform.Maui.Linux.Gtk4.Hosting;

namespace BlazorHybridTutorial;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp
            .CreateBuilder()
            .UseMauiAppLinuxGtk4<App>();

        return builder.Build();
    }
}
