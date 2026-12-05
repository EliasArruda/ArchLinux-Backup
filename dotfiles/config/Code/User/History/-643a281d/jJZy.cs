using Photino.Blazor;

var builder = PhotinoBlazorApp.CreateBuilder(args);

// Blazor
builder.RootComponents.Add<App>("#app");

// Janela nativa
builder.ConfigureMainWindow(window =>
{
    window
        .SetTitle("Voxen")
        .SetSize(1200, 800)
        .SetDevToolsEnabled(true);
});

await using var app = builder.Build();

return app.Run();
