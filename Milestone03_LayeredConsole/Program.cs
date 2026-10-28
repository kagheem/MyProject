using Milestone03_LayeredConsole.Application;
using Milestone03_LayeredConsole.Infrastructure;
using Milestone03_LayeredConsole.Presentation;

namespace Milestone03_LayeredConsole;

class Program
{
    static void Main(string[] args)
    {
        // Build the storage layer.
        UserRepository users = new UserRepository(Path.Combine(AppContext.BaseDirectory, "users.json"));
        ExpenseRepository expenseRepo = new ExpenseRepository(Path.Combine(AppContext.BaseDirectory, "expenses.json"));

        // Build the rules layer, handing each service the helpers it needs.
        AuthService auth = new AuthService(users);
        ExpenseService expenses = new ExpenseService(expenseRepo, auth);

        // Build the screen layer and start it.
        ConsoleApp app = new ConsoleApp(auth, expenses);
        app.Run();
    }
}