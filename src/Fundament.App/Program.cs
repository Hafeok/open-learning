using System.Runtime.Versioning;
using Fundament.App;
using Fundament.App.Services;
using Fundament.Domain.Content;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

[assembly: SupportedOSPlatform("browser")]

WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");

builder.Services.AddSingleton(new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IContentSource, HttpContentSource>();
builder.Services.AddSingleton<IContentCache, BrowserContentCache>();
builder.Services.AddSingleton<ContentLibrary>();
builder.Services.AddSingleton<Device>();
builder.Services.AddSingleton<AppState>();

await builder.Build().RunAsync();
