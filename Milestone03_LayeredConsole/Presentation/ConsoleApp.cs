using Milestone03_LayeredConsole.Application;
using Milestone03_LayeredConsole.Domain;

namespace Milestone03_LayeredConsole.Presentation;

public class ConsoleApp
{
    private readonly AuthService _auth;
    private readonly ExpenseService _expenses;

    public ConsoleApp(AuthService auth, ExpenseService expenses)
    {
        _auth = auth;
        _expenses = expenses;
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            if (_auth.IsLoggedIn)
            {
                running = ShowExpenseMenu();
            }
            else
            {
                running = ShowWelcomeMenu();
            }

            Console.WriteLine();
        }

        Console.WriteLine("Goodbye!");
    }

    // Each menu returns true to keep running, or false to exit the app.
    private bool ShowWelcomeMenu()
    {
        Console.WriteLine("=== Expense Tracker ===");
        Console.WriteLine("1. Register");
        Console.WriteLine("2. Login");
        Console.WriteLine("0. Exit");
        Console.Write("Choose an option: ");

        string? choice = Console.ReadLine();

        if (choice == "1")
        {
            Register();
        }
        else if (choice == "2")
        {
            Login();
        }
        else if (choice == "0")
        {
            return false;
        }
        else
        {
            Console.WriteLine("Invalid option. Try again.");
        }

        return true;
    }

    private bool ShowExpenseMenu()
    {
        Console.WriteLine($"=== Expense Tracker (logged in as {_auth.CurrentUser?.Username}) ===");
        Console.WriteLine("1. Add expense");
        Console.WriteLine("2. List my expenses");
        Console.WriteLine("3. Find expense");
        Console.WriteLine("4. Delete expense");
        Console.WriteLine("5. Logout");
        Console.WriteLine("0. Exit");
        Console.Write("Choose an option: ");

        string? choice = Console.ReadLine();

        if (choice == "1")
        {
            AddExpense();
        }
        else if (choice == "2")
        {
            ListExpenses();
        }
        else if (choice == "3")
        {
            FindExpense();
        }
        else if (choice == "4")
        {
            DeleteExpense();
        }
        else if (choice == "5")
        {
            _auth.Logout();
            Console.WriteLine("Logged out.");
        }
        else if (choice == "0")
        {
            return false;
        }
        else
        {
            Console.WriteLine("Invalid option. Try again.");
        }

        return true;
    }

    private void Register()
    {
        Console.Write("Username: ");
        string? username = Console.ReadLine();

        Console.Write("Password: ");
        string? password = Console.ReadLine();

        try
        {
            _auth.Register(username ?? "", password ?? "");
            Console.WriteLine("Registered. You can now log in.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Could not register: " + ex.Message);
        }
    }

    private void Login()
    {
        Console.Write("Username: ");
        string? username = Console.ReadLine();

        Console.Write("Password: ");
        string? password = Console.ReadLine();

        if (_auth.Login(username ?? "", password ?? ""))
        {
            Console.WriteLine($"Welcome, {_auth.CurrentUser?.Username}!");
        }
        else
        {
            Console.WriteLine("Wrong username or password.");
        }
    }

    private void AddExpense()
    {
        Console.Write("Description: ");
        string? description = Console.ReadLine();

        Console.Write("Amount: ");
        string? amountText = Console.ReadLine();

        if (!decimal.TryParse(amountText, out decimal amount))
        {
            Console.WriteLine("Amount must be a number.");
            return;
        }

        try
        {
            _expenses.AddExpense(description ?? "", amount);
            Console.WriteLine("Expense added.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Could not add expense: " + ex.Message);
        }
    }

    private void ListExpenses()
    {
        List<Expense> list = _expenses.GetMyExpenses();

        if (list.Count == 0)
        {
            Console.WriteLine("No expenses yet.");
        }
        else
        {
            PrintList(list);
        }
    }

    private void FindExpense()
    {
        Console.Write("Search for: ");
        string? text = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Search text cannot be empty.");
            return;
        }

        List<Expense> found = _expenses.FindMyExpenses(text);

        if (found.Count == 0)
        {
            Console.WriteLine("No matching expenses.");
        }
        else
        {
            PrintList(found);
        }
    }

    private void DeleteExpense()
    {
        List<Expense> list = _expenses.GetMyExpenses();

        if (list.Count == 0)
        {
            Console.WriteLine("No expenses to delete.");
            return;
        }

        PrintList(list);

        Console.Write("Id to delete: ");
        string? idText = Console.ReadLine();

        if (!int.TryParse(idText, out int id))
        {
            Console.WriteLine("Please type a whole number.");
            return;
        }

        try
        {
            _expenses.DeleteExpense(id);
            Console.WriteLine("Expense deleted.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Could not delete: " + ex.Message);
        }
    }

    private static void PrintList(List<Expense> list)
    {
        foreach (Expense expense in list)
        {
            Console.WriteLine(expense);
        }
    }
}