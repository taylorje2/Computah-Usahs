using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ComputahUsahs.Data;
using ComputahUsahs.Models;
using ComputahUsahs.Services;
using Microsoft.AspNetCore.DataProtection;

// Creates the MVC application and registers configuration, database, identity, and repository services.
var builder = WebApplication.CreateBuilder(args);

// Build the SQLite connection from the application's DefaultConnection configuration.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Configure ASP.NET Core Identity and the shared application database.
builder.Services.AddDefaultIdentity<User>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Share authentication data protection keys with the API application.
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(
        Path.Combine(builder.Environment.ContentRootPath, "../SharedKeys")))
    .SetApplicationName("ComputahUsahs");

// Name the MVC authentication cookie so browser requests remain consistent.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = ".ComputahUsahs.Auth";
    options.Cookie.Path = "/";
});

// Register MVC, repositories, rich-text sanitization, and antiforgery services.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<ITicketRepository, TicketRepository>();
builder.Services.AddScoped<IContributorRepository, ContributorRepository>();
builder.Services.AddScoped<IInvitationRepository, InvitationRepository>();
builder.Services.AddScoped<IResourceRepository, ResourceRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<RichTextSanitizer>();
builder.Services.AddAntiforgery(options =>
{
    options.Cookie.Name = ".ComputahUsahs.Antiforgery";
    options.HeaderName = "RequestVerificationToken";
});

// Build the application instance after all container registrations are complete.
var app = builder.Build();

// Use detailed migration diagnostics during development and redirect production failures.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // Enforce HTTPS policy in production while allowing the browser to remember it.
    app.UseHsts();
}

// Configure middleware in request-processing order.
app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Route requests to the project dashboard by default.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Projects}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
