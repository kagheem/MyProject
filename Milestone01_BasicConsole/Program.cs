using System.Text.Json;

namespace Milestone01_BasicConsole;

class Program
{
    static List<string> descriptions = new List<string>();
    static List<decimal> amounts = new List<decimal>();

    // Where the data is saved. AppContext.BaseDirectory is the folder the app runs from.
    static string descriptionsFile = Path.Combine(AppContext.BaseDirectory, "descriptions.json");
    static string amountsFile = Path.Combine(AppContext.BaseDirectory, "amounts.json");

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
        string descriptionsJson = JsonSerializer.Serialize(descriptions);
        string amountsJson = JsonSerializer.Serialize(amounts);

        File.WriteAllText(descriptionsFile, descriptionsJson);
        File.WriteAllText(amountsFile, amountsJson);
    }

    static void LoadData()
    {
        // First run: the files do not exist yet, so we start with empty lists.
        if (!File.Exists(descriptionsFile) || !File.Exists(amountsFile))
        {
            return;
        }

        try
        {
            string descriptionsJson = File.ReadAllText(descriptionsFile);
            string amountsJson = File.ReadAllText(amountsFile);

            List<string>? loadedDescriptions = JsonSerializer.Deserialize<List<string>>(descriptionsJson);
            List<decimal>? loadedAmounts = JsonSerializer.Deserialize<List<decimal>>(amountsJson);

            if (loadedDescriptions != null && loadedAmounts != null
                && loadedDescriptions.Count == loadedAmounts.Count)
            {
                descriptions = loadedDescriptions;
                amounts = loadedAmounts;
            }
        }
        catch (JsonException)
        {
            Console.WriteLine("Saved files could not be read. Starting with an empty list.");
        }
    }

    static void AddExpense()
    {
        Console.Write("Description: ");
        string? description = Console.ReadLine();

        Console.Write("Amount: ");
        string? amountText = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(description))
        {
            Console.WriteLine("Description cannot be empty.");
        }
        else if (!decimal.TryParse(amountText, out decimal amount))
        {
            Console.WriteLine("Amount must be a number.");
        }
        else
        {
            descriptions.Add(description);
            amounts.Add(amount);
            SaveData();
            Console.WriteLine("Expense added.");
        }
    }

    static void PrintExpenses()
    {
        for (int i = 0; i < descriptions.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {descriptions[i]} - {amounts[i]}");
        }
    }

    static void ListExpenses()
    {
        if (descriptions.Count == 0)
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

        for (int i = 0; i < descriptions.Count; i++)
        {
            if (descriptions[i].Contains(searchText, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"{i + 1}. {descriptions[i]} - {amounts[i]}");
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
        if (descriptions.Count == 0)
        {
            Console.WriteLine("No expenses to delete.");
            return;
        }

        PrintExpenses();

        Console.Write("Number to delete: ");
        string? numberText = Console.ReadLine();

        if (!int.TryParse(numberText, out int number))
        {
            Console.WriteLine("Please type a whole number.");
        }
        else if (number < 1 || number > descriptions.Count)
        {
            Console.WriteLine("That number is not in the list.");
        }
        else
        {
            int index = number - 1;
            descriptions.RemoveAt(index);
            amounts.RemoveAt(index);
            SaveData();
            Console.WriteLine("Expense deleted.");
        }
    }
}