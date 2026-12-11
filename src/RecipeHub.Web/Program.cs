using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecipeHub.Application.Interfaces.Repositories;
using RecipeHub.Infrastructure.Data;
using RecipeHub.Infrastructure.Identity;
using RecipeHub.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ── 1. Databáze (DbContext přes SQL Server LocalDB) ──────────────────────────
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<RecipeHubDbContext>(options =>
    options.UseSqlServer(connectionString));

// ── 2. ASP.NET Core Identity s rolemi (Admin a User) ─────────────────────────
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Základní nastavení vhodné pro studentský projekt
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<RecipeHubDbContext>()
.AddDefaultTokenProviders();

// ── 3. Generický Repository pattern (DI registrace) ─────────────────────────
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// ── 4. MVC a Razor Pages ────────────────────────────────────────────────────
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// ── 5. HTTP request pipeline ────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Routování pro Area Admin
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

// Výchozí routování pro klientskou část
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
