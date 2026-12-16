using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecipeHub.Application.Interfaces.Services;
using RecipeHub.Application.Services;
using RecipeHub.Domain.Interfaces;
using RecipeHub.Domain.Interfaces.Repositories;
using RecipeHub.Infrastructure.Data;
using RecipeHub.Infrastructure.Identity;
using RecipeHub.Infrastructure.Repositories;
using RecipeHub.Infrastructure.Services;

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

// Konfigurace cest autentizační cookie pro vlastní AccountController
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// ── 3. Repozitáře a aplikační služby (DI registrace) ─────────────────────────
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IRecipeRepository, RecipeRepository>();
builder.Services.AddScoped<IMealPlanRepository, MealPlanRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();
builder.Services.AddScoped<IAuthenticationProvider, IdentityAuthenticationProvider>();
builder.Services.AddScoped<IUserAdministrationProvider, IdentityUserAdministrationProvider>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IIngredientService, IngredientService>();
builder.Services.AddScoped<IDietaryPreferenceService, DietaryPreferenceService>();
builder.Services.AddScoped<IRecipeService, RecipeService>();
builder.Services.AddScoped<ICommentService, CommentService>();
builder.Services.AddScoped<IMealPlanService, MealPlanService>();
builder.Services.AddScoped<IUserAdminService, UserAdminService>();

// ── 4. MVC ───────────────────────────────────────────────────────────────────
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ── 5. Inicializace databáze a seed dat při startu ──────────────────────────
await DbInitializer.SeedAsync(app.Services, app.Configuration);

// ── 6. HTTP request pipeline ────────────────────────────────────────────────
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

app.Run();
