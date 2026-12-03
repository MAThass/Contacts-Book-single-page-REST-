using net_pc_interview_backend.Data;
using Microsoft.EntityFrameworkCore;
using net_pc_interview_backend.Entities;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Register MVC controllers and Swagger for API documentation
builder.Services.AddControllers(); 
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure cookie-based authentication
// HttpOnly prevents JS access, SameSite=Strict blocks cross-site requests
// SecurePolicy=SameAsRequest marks the cookie Secure on HTTPS, while still
// allowing plain HTTP (the Docker container serves HTTP only)
// OnRedirectToLogin replaced with 401 response - required for Blazor WASM (no MVC login page)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "AuthCookie";
        options.Cookie.HttpOnly = true; 
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; 
        
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorization();

// Register Entity Framework with SQLite, connection string from appsettings.json
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Create database schema if it does not exist
// If the Contacts table is empty, insert 3 sample contacts
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
    
    if (!dbContext.Contacts.Any())
    {
        dbContext.Contacts.AddRange(
            new Contact { FirstName = "Mark", LastName = "Otto", Email = "ott@example.com", Phone = "632109876", BirthDate = new DateTime(1988, 3, 15), Category = "Prywatny" },
            new Contact { FirstName = "Jacob", LastName = "Thornton", Email = "jath@example.com", Phone = "098765432", BirthDate = new DateTime(1992, 7, 24), Category = "Służbowy", Subcategory = "Klient" },
            new Contact { FirstName = "Larry", LastName = "the Bird", Email = "bird@example.com", Phone = "123456789", BirthDate = new DateTime(1985, 11, 2), Category = "Inny", Subcategory = "Znajomy ze szkoły" }
        );
        dbContext.SaveChanges();
    }
}

// Swagger available only in Development environment
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



// Serve Blazor WASM files and other static assets
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.UseRouting();

// Authentication must come before Authorization in the pipeline
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Fallback to index.html - required for Blazor client-side routing
app.MapFallbackToFile("index.html");

app.Run();

