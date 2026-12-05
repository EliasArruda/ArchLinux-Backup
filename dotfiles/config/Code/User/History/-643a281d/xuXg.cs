using Photino.Blazor;

var builder = PhotinoBlazorApp.CreateBuilder(args);

builder.RootComponents.Add<Voxen.App>("#app");

builder.ConfigureMainWindow(window =>
{
    window
        .SetTitle("Voxen")
        .SetSize(1000, 700)
        .Center();
});

await using var app = builder.Build();

return app.Run();
