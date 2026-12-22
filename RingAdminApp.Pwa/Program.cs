using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using RingAdminApp.Pwa;
using Ring.Shared.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Servizi condivisi: database Supabase, privacy, dialoghi, memoria locale...
builder.Services.AddRingServices();

await builder.Build().RunAsync();
