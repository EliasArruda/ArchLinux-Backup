using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using VeyraScreen.Shared.Extensions;
using VeyraScreen.Shared.Services.Room;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddInjectionExtension();

await builder.Build().RunAsync();
