using System.ComponentModel;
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
    }
}
