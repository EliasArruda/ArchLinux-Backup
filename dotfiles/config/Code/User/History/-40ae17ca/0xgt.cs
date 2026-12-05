using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using VeyraScreen.Client.Services.Room;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddSingleton<RoomManager>();

await builder.Build().RunAsync();
