using Milestone04_Database.Application;
using Milestone04_Database.Infrastructure;
using Milestone04_Database.Presentation;

namespace Milestone04_Database;

class Program
{
    static void Main(string[] args)
    {
        // The front desk to the database. "using" closes it when the app ends.
        using AppDbContext db = new AppDbContext();

        // Storage layer: now talks to the database instead of JSON files.
        UserRepository users = new UserRepository(db);
        ExpenseRepository expenseRepo = new ExpenseRepository(db);

        // Rules layer: unchanged.
        AuthService auth = new AuthService(users);
        ExpenseService expenses = new ExpenseService(expenseRepo, auth);

        // Screen layer: unchanged.
        ConsoleApp app = new ConsoleApp(auth, expenses);
        app.Run();
    }
}