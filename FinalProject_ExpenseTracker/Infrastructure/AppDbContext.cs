using Microsoft.EntityFrameworkCore;
using FinalProject_ExpenseTracker.Domain;

namespace FinalProject_ExpenseTracker.Infrastructure;

public class AppDbContext : DbContext
{
    // Each DbSet is one table in the database.
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Expense> Expenses => Set<Expense>();

    // The final project gets its own database, separate from the milestones.
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(
            @"Server=(localdb)\MSSQLLocalDB;Database=ExpenseTrackerFinalDb;Trusted_Connection=True;TrustServerCertificate=True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.HasKey(u => u.Id);

            user.Property(u => u.Username).IsRequired().HasMaxLength(50);
            user.Property(u => u.PasswordHash).IsRequired();
            user.Property(u => u.PasswordSalt).IsRequired();
            user.Property(u => u.Role).IsRequired().HasMaxLength(20);

            // No two users can have the same username.
            user.HasIndex(u => u.Username).IsUnique();
        });

        modelBuilder.Entity<Category>(category =>
        {
            category.HasKey(c => c.Id);

            category.Property(c => c.Name).IsRequired().HasMaxLength(50);

            // Relationship 1: one user has many categories.
            category.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(c => c.OwnerId)
                    .OnDelete(DeleteBehavior.Cascade);

            // A user cannot have two categories with the same name.
            category.HasIndex(c => new { c.OwnerId, c.Name }).IsUnique();
        });

        modelBuilder.Entity<Expense>(expense =>
        {
            expense.HasKey(e => e.Id);

            expense.Property(e => e.Description).IsRequired().HasMaxLength(200);
            expense.Property(e => e.Amount).HasPrecision(18, 2);
            expense.Property(e => e.Date).IsRequired();

            // Relationship 2: one user has many expenses.
            expense.HasOne<User>()
                   .WithMany()
                   .HasForeignKey(e => e.OwnerId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relationship 3: one category has many expenses (the category is optional).
            // Restrict means a category that still has expenses cannot be deleted.
            expense.HasOne<Category>()
                   .WithMany()
                   .HasForeignKey(e => e.CategoryId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict);
        });
    }
}