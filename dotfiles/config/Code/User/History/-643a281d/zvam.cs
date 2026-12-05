using Photino.Blazor;
using Voxen;
using Voxen.home.sukespinho.studyprojects.NUXTJS_PROJECTS.Voxen;

var builder = PhotinoBlazorApp.CreateBuilder(args);

builder.RootComponents.Add<Routes>("#app");

builder.ConfigureMainWindow(window =>
{
    window
        .SetTitle("Voxen")
        .SetSize(1000, 700)
        .Center();
});

await using var app = builder.Build();

return app.Run();
