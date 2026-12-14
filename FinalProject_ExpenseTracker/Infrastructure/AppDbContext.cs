using Microsoft.EntityFrameworkCore;
using FinalProject_ExpenseTracker.Domain;

namespace FinalProject_ExpenseTracker.Infrastructure;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Expense> Expenses => Set<Expense>();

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

            user.HasIndex(u => u.Username).IsUnique();
        });

        modelBuilder.Entity<Category>(category =>
        {
            category.HasKey(c => c.Id);

            category.Property(c => c.Name).IsRequired().HasMaxLength(50);

            category.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(c => c.OwnerId)
                    .OnDelete(DeleteBehavior.Cascade);

            category.HasIndex(c => new { c.OwnerId, c.Name }).IsUnique();
        });

        modelBuilder.Entity<Expense>(expense =>
        {
            expense.HasKey(e => e.Id);

            expense.Property(e => e.Description).IsRequired().HasMaxLength(200);
            expense.Property(e => e.Amount).HasPrecision(18, 2);
            expense.Property(e => e.Date).IsRequired();

            expense.HasOne<User>()
                   .WithMany()
                   .HasForeignKey(e => e.OwnerId)
                   .OnDelete(DeleteBehavior.Cascade);

            expense.HasOne<Category>()
                   .WithMany()
                   .HasForeignKey(e => e.CategoryId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict);
        });
    }
}