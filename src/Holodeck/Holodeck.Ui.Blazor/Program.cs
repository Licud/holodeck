using Holodeck.Ui.Blazor;
using Holodeck.Ui.Blazor.DependencyInjection;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddHolodeckUi(builder.Configuration, builder.HostEnvironment.BaseAddress);

await builder.Build().RunAsync();
