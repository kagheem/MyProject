using System.Text.Json;

namespace Milestone02_OOP;

class Program
{
    // One list of Expense objects replaces the two parallel lists from Milestone 01.
    static List<Expense> expenses = new List<Expense>();

    static string dataFile = Path.Combine(AppContext.BaseDirectory, "expenses.json");

    // WriteIndented makes the JSON file easy to read when you open it.
    static JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };

    static void Main(string[] args)
    {
        LoadData();

        bool running = true;

        while (running)
        {
            ShowMenu();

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
            else if (choice == "0")
            {
                running = false;
            }
            else
            {
                Console.WriteLine("Invalid option. Try again.");
            }

            Console.WriteLine();
        }

        Console.WriteLine("Goodbye!");
    }

    static void ShowMenu()
    {
        Console.WriteLine("=== Expense Tracker ===");
        Console.WriteLine("1. Add expense");
        Console.WriteLine("2. List expenses");
        Console.WriteLine("3. Find expense");
        Console.WriteLine("4. Delete expense");
        Console.WriteLine("0. Exit");
        Console.Write("Choose an option: ");
    }

    static void SaveData()
    {
        string json = JsonSerializer.Serialize(expenses, jsonOptions);
        File.WriteAllText(dataFile, json);
    }

    static void LoadData()
    {
        if (!File.Exists(dataFile))
        {
            return;
        }

        try
        {
            string json = File.ReadAllText(dataFile);
            List<Expense>? loaded = JsonSerializer.Deserialize<List<Expense>>(json);

            if (loaded != null)
            {
                expenses = loaded;
            }
        }
        catch (JsonException)
        {
            Console.WriteLine("Saved file could not be read. Starting with an empty list.");
        }
        catch (ArgumentException)
        {
            Console.WriteLine("Saved file contains invalid data. Starting with an empty list.");
        }
    }

    // Gives the next free Id: one more than the biggest Id in use.
    static int GetNextId()
    {
        int maxId = 0;

        foreach (Expense expense in expenses)
        {
            if (expense.Id > maxId)
            {
                maxId = expense.Id;
            }
        }

        return maxId + 1;
    }

    static void AddExpense()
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
            // description can be null here, so we pass an empty string in that case.
            // The Expense constructor will reject it with a clear message.
            Expense expense = new Expense(GetNextId(), description ?? "", amount, DateTime.Today);
            expenses.Add(expense);
            SaveData();
            Console.WriteLine("Expense added.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Could not add expense: " + ex.Message);
        }
    }

    static void PrintExpenses()
    {
        foreach (Expense expense in expenses)
        {
            Console.WriteLine(expense);
        }
    }

    static void ListExpenses()
    {
        if (expenses.Count == 0)
        {
            Console.WriteLine("No expenses yet.");
        }
        else
        {
            PrintExpenses();
        }
    }

    static void FindExpense()
    {
        Console.Write("Search for: ");
        string? searchText = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(searchText))
        {
            Console.WriteLine("Search text cannot be empty.");
            return;
        }

        bool found = false;

        foreach (Expense expense in expenses)
        {
            if (expense.Description.Contains(searchText, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(expense);
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No matching expenses.");
        }
    }

    static void DeleteExpense()
    {
        if (expenses.Count == 0)
        {
            Console.WriteLine("No expenses to delete.");
            return;
        }

        PrintExpenses();

        Console.Write("Id to delete: ");
        string? idText = Console.ReadLine();

        if (!int.TryParse(idText, out int id))
        {
            Console.WriteLine("Please type a whole number.");
            return;
        }

        Expense? toDelete = null;

        foreach (Expense expense in expenses)
        {
            if (expense.Id == id)
            {
                toDelete = expense;
            }
        }

        if (toDelete == null)
        {
            Console.WriteLine("No expense with that Id.");
        }
        else
        {
            expenses.Remove(toDelete);
            SaveData();
            Console.WriteLine("Expense deleted.");
        }
    }
}