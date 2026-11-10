using Microsoft.EntityFrameworkCore;
using Milestone04_Database.Domain;

namespace Milestone04_Database.Infrastructure;

public class AppDbContext : DbContext
{
    // Each DbSet is one table in the database.
    public DbSet<User> Users => Set<User>();
    public DbSet<Expense> Expenses => Set<Expense>();

    // Tells EF Core which database to connect to.
    // (localdb)\MSSQLLocalDB is the database you saw in SQL Server Object Explorer.
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(
            @"Server=(localdb)\MSSQLLocalDB;Database=ExpenseTrackerDb;Trusted_Connection=True;TrustServerCertificate=True");
    }

    // Tells EF Core the rules for the tables.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.HasKey(u => u.Id);

            user.Property(u => u.Username).IsRequired().HasMaxLength(50);
            user.Property(u => u.PasswordHash).IsRequired();
            user.Property(u => u.PasswordSalt).IsRequired();

            // No two users can have the same username.
            user.HasIndex(u => u.Username).IsUnique();
        });

        modelBuilder.Entity<Expense>(expense =>
        {
            expense.HasKey(e => e.Id);

            expense.Property(e => e.Description).IsRequired().HasMaxLength(200);
            expense.Property(e => e.Amount).HasPrecision(18, 2);

            // This is the new line. It gives the Date column to EF Core,
            // so it can fill the 'date' value of the Expense constructor.
            expense.Property(e => e.Date).IsRequired();

            // The relationship: one user has many expenses.
            // OwnerId is the foreign key that points to a row in Users.
            expense.HasOne<User>()
                   .WithMany()
                   .HasForeignKey(e => e.OwnerId)
                   .OnDelete(DeleteBehavior.Cascade);
        });
    }
}