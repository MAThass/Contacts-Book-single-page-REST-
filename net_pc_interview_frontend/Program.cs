using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Authorization; // POTRZEBNE
using net_pc_interview_frontend;

// Entry point of the Blazor WebAssembly frontend
// Registers all services required before the app starts
var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Register root components - App is the component tree entry, HeadOutlet manages <head> tags
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// HttpClient pointed at the backend host - used by all pages to call the REST API
builder.Services.AddScoped(sp => new HttpClient 
{ 
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) 
});

// Enable Blazor's built-in authorization system (required for AuthorizeView and [Authorize])
builder.Services.AddAuthorizationCore();
// Provide authentication state as a cascading value to all components in the tree
builder.Services.AddCascadingAuthenticationState();

// Register CookieAuthenticationStateProvider as the AuthenticationStateProvider
// Blazor will call it automatically whenever auth state is needed
builder.Services.AddScoped<AuthenticationStateProvider, CookieAuthenticationStateProvider>();

// Also register as concrete type so Login.razor and MainLayout.razor can inject it directly
// and call NotifyUserLogin / NotifyUserLogout without casting
builder.Services.AddScoped(sp => (CookieAuthenticationStateProvider)sp.GetRequiredService<AuthenticationStateProvider>());

await builder.Build().RunAsync();