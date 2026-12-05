using Photino.Blazor;
using Voxen;

var builder = PhotinoBlazorApp.CreateBuilder(args);


builder.ConfigureMainWindow(window =>
{
    window
        .SetTitle("Voxen")
        .SetSize(1000, 700)
        .Center();
});

await using var app = builder.Build();

return app.Run();
