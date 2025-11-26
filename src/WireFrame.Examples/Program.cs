using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using WireFrame.Examples;
using WireFrame.Examples.Services;
using WireFrame.UI.Extensions;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Register WireFrame UI services
builder.Services.AddWireFrameUI();
builder.Services.AddScoped<ThemeService>();

await builder.Build().RunAsync();
