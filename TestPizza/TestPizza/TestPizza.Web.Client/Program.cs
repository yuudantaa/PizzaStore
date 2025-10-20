using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TestPizza.Shared.Method;
using TestPizza.Shared.Services;
using TestPizza.Web.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Add device-specific services used by the TestPizza.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();
builder.Services.AddScoped<OrderState>();
await builder.Build().RunAsync();
