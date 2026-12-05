using System.ComponentModel;
using Photino.Blazor;

namespace CareerOS;

class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        var build = PhotinoBlazorAppBuilder.CreateDefault(args);
    }
}
