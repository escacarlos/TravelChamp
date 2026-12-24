using TravelChamp.Web.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using TravelChamp.Web.Data;
using TravelChamp.Web.Services;

var builder = WebApplication.CreateBuilder(args);

var password = Environment.GetEnvironmentVariable("TRAVELCHAMP_PG_PASSWORD");
if (string.IsNullOrWhiteSpace(password))
{
    throw new InvalidOperationException(
        "TRAVELCHAMP_PG_PASSWORD is required. Configure it in the environment running TravelChamp.");
}

var host = Environment.GetEnvironmentVariable("TRAVELCHAMP_PG_HOST") ?? "localhost";
var port = Environment.GetEnvironmentVariable("TRAVELCHAMP_PG_PORT") ?? "5432";
var database = Environment.GetEnvironmentVariable("TRAVELCHAMP_PG_DATABASE") ?? "travelchamp";
var username = Environment.GetEnvironmentVariable("TRAVELCHAMP_PG_USER") ?? "postgres";

var connectionString =
    $"Host={host};Port={port};Database={database};Username={username};Password={password}";

builder.Services.AddDbContext<TravelChampDbContext>(
    options => options.UseNpgsql(connectionString));

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 10;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddEntityFrameworkStores<TravelChampDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddAuthorization();
builder.Services.AddRazorPages();
builder.Services.AddScoped<TripArchiveService>();
builder.Services.AddCascadingAuthenticationState();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

await IdentitySeeder.SeedAsync(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapRazorPages();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
