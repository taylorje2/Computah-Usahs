using Microsoft.EntityFrameworkCore;
using ComputahUsahs.Data;
using ComputahUsahs.Services;
using ComputahUsahs.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.DataProtection;

// Creates the API application and registers configuration, database, identity, and API services.
var builder = WebApplication.CreateBuilder(args);

// Register MVC-compatible API controllers and OpenAPI discovery.
builder.Services.AddControllersWithViews();
builder.Services.AddOpenApi();

// Build the SQLite connection from the application's DefaultConnection configuration.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Configure ASP.NET Core Identity and the shared application database.
builder.Services.AddDefaultIdentity<User>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Share authentication data protection keys with the MVC application.
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(
        Path.Combine(builder.Environment.ContentRootPath, "../SharedKeys")))
    .SetApplicationName("ComputahUsahs");

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = ".ComputahUsahs.Auth";
    options.Cookie.Path = "/";
});

// Register repositories and rich-text sanitization used by API endpoints.
builder.Services.AddScoped<ITicketRepository, TicketRepository>();
builder.Services.AddScoped<IContributorRepository, ContributorRepository>();
builder.Services.AddScoped<IInvitationRepository, InvitationRepository>();
builder.Services.AddScoped<IResourceRepository, ResourceRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<RichTextSanitizer>();

// Permit credentialed browser requests from the local MVC origin.
builder.Services.AddCors(options =>
{
    options.AddPolicy("MvcClient", policy =>
    {
        policy.WithOrigins("http://localhost:5290")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddAntiforgery(options =>
{
    options.Cookie.Name = ".ComputahUsahs.Antiforgery";
    options.HeaderName = "RequestVerificationToken";
});

// Build the application after all service registrations are complete.
var app = builder.Build();

// Expose OpenAPI metadata only in the development environment.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Configure middleware in request-processing order.
app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("MvcClient");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
