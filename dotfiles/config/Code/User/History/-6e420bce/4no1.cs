using Microsoft.Extensions.DependencyInjection;
using Photino.Blazor;

namespace CareerOS;

class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        var builder = PhotinoBlazorAppBuilder.CreateDefault(args);
        builder.Services.AddLogging();
        builder.RootComponents.Add<App>("app");
        var app = builder.Build();

        app.MainWindow
            .SetTitle("CareerOS")
            .SetSize(1200, 800)
            .Center();
        app.Run();
    }
}
