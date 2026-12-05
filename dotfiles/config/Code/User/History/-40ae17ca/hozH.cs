using KristofferStrube.Blazor.MediaCaptureStreams;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddMediaDevicesService();

await builder.Build().RunAsync();
