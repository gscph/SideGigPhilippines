using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using SideGigPh.FrontDoor;
using SideGigPh.FrontDoor.Localization;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// The published index.html already holds the finished page (BlazorWasmPreRendering.Build, csproj) and names its own root
// components; they are added here only when it doesn't (a local `dotnet run`).
if (!builder.RootComponents.Any())
{
    builder.RootComponents.Add<App>("#app");
    builder.RootComponents.Add<HeadOutlet>("head::after");
}

ConfigureServices(builder.Services, builder.Configuration);

await builder.Build().RunAsync();

// A static local function by this name: the publish-time prerender calls it too, so the page renders the same there.
// The page's services: MudBlazor, the language and the few browser calls.
static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
{
    services.AddMudServices();
    services.AddScoped<PageLanguage>();
    services.AddScoped<PageScript>();
}
