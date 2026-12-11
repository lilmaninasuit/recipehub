using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RecipeHub.Domain.Entities;
using RecipeHub.Infrastructure.Identity;

namespace RecipeHub.Infrastructure.Data;

/// <summary>
/// Databázový kontext aplikace RecipeHub.
/// Integruje ASP.NET Core Identity s vlastním modelem ApplicationUser
/// a eviduje DbSet pro všech 8 doménových entit a vazební entity.
/// </summary>
public class RecipeHubDbContext : IdentityDbContext<ApplicationUser>
{
    public RecipeHubDbContext(DbContextOptions<RecipeHubDbContext> options)
        : base(options)
    {
    }

    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<RecipeIngredient> RecipeIngredients => Set<RecipeIngredient>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<DietaryPreference> DietaryPreferences => Set<DietaryPreference>();
    public DbSet<RecipeDietaryPreference> RecipeDietaryPreferences => Set<RecipeDietaryPreference>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<MealPlan> MealPlans => Set<MealPlan>();
    public DbSet<MealPlanEntry> MealPlanEntries => Set<MealPlanEntry>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Nezbytné pro správné vytvoření Identity tabulek (AspNetUsers, AspNetRoles atd.)
        base.OnModelCreating(builder);

        // ── 1. Category -> Recipe (1:N) ──────────────────────────────────────
        builder.Entity<Recipe>()
            .HasOne(r => r.Category)
            .WithMany(c => c.Recipes)
            .HasForeignKey(r => r.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // ── 2. Recipe -> ApplicationUser (Author) ────────────────────────────
        builder.Entity<Recipe>()
            .HasOne(typeof(ApplicationUser), nameof(Recipe.Author))
            .WithMany()
            .HasForeignKey(nameof(Recipe.AuthorId))
            .OnDelete(DeleteBehavior.Restrict);

        // ── 3. RecipeIngredient (M:N mezi Recipe a Ingredient) ───────────────
        builder.Entity<RecipeIngredient>()
            .HasOne(ri => ri.Recipe)
            .WithMany(r => r.RecipeIngredients)
            .HasForeignKey(ri => ri.RecipeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<RecipeIngredient>()
            .HasOne(ri => ri.Ingredient)
            .WithMany(i => i.RecipeIngredients)
            .HasForeignKey(ri => ri.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<RecipeIngredient>()
            .Property(ri => ri.Quantity)
            .HasPrecision(10, 2);

        // ── 4. RecipeDietaryPreference (M:N mezi Recipe a DietaryPreference) ─
        builder.Entity<RecipeDietaryPreference>()
            .HasOne(rdp => rdp.Recipe)
            .WithMany(r => r.RecipeDietaryPreferences)
            .HasForeignKey(rdp => rdp.RecipeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<RecipeDietaryPreference>()
            .HasOne(rdp => rdp.DietaryPreference)
            .WithMany(dp => dp.RecipeDietaryPreferences)
            .HasForeignKey(rdp => rdp.DietaryPreferenceId)
            .OnDelete(DeleteBehavior.Cascade);

        // ── 5. Comment (vazba na Recipe a ApplicationUser) ───────────────────
        builder.Entity<Comment>()
            .HasOne(c => c.Recipe)
            .WithMany(r => r.Comments)
            .HasForeignKey(c => c.RecipeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Comment>()
            .HasOne(typeof(ApplicationUser), nameof(Comment.Author))
            .WithMany()
            .HasForeignKey(nameof(Comment.AuthorId))
            .OnDelete(DeleteBehavior.Restrict);

        // ── 6. MealPlan (vlastník ApplicationUser) ───────────────────────────
        builder.Entity<MealPlan>()
            .HasOne(typeof(ApplicationUser), nameof(MealPlan.Owner))
            .WithMany()
            .HasForeignKey(nameof(MealPlan.OwnerId))
            .OnDelete(DeleteBehavior.Cascade);

        // ── 7. MealPlanEntry (vazba na MealPlan a Recipe) ────────────────────
        builder.Entity<MealPlanEntry>()
            .HasOne(mpe => mpe.MealPlan)
            .WithMany(mp => mp.Entries)
            .HasForeignKey(mpe => mpe.MealPlanId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<MealPlanEntry>()
            .HasOne(mpe => mpe.Recipe)
            .WithMany(r => r.MealPlanEntries)
            .HasForeignKey(mpe => mpe.RecipeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
