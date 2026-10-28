using System.Text.Json;
using Milestone03_LayeredConsole.Domain;

namespace Milestone03_LayeredConsole.Infrastructure;

public class ExpenseRepository
{
    private readonly string _filePath;
    private List<Expense> _expenses = new List<Expense>();

    private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
    {
        WriteIndented = true
    };

    public ExpenseRepository(string filePath)
    {
        _filePath = filePath;
        Load();
    }

    // Only the expenses that belong to one user.
    public List<Expense> GetByOwner(int ownerId)
    {
        List<Expense> result = new List<Expense>();

        foreach (Expense expense in _expenses)
        {
            if (expense.OwnerId == ownerId)
            {
                result.Add(expense);
            }
        }

        return result;
    }

    public Expense? GetById(int id)
    {
        foreach (Expense expense in _expenses)
        {
            if (expense.Id == id)
            {
                return expense;
            }
        }

        return null;
    }

    public int GetNextId()
    {
        int maxId = 0;

        foreach (Expense expense in _expenses)
        {
            if (expense.Id > maxId)
            {
                maxId = expense.Id;
            }
        }

        return maxId + 1;
    }

    public void Add(Expense expense)
    {
        _expenses.Add(expense);
        Save();
    }

    public void Remove(Expense expense)
    {
        _expenses.Remove(expense);
        Save();
    }

    private void Save()
    {
        string json = JsonSerializer.Serialize(_expenses, JsonOptions);
        File.WriteAllText(_filePath, json);
    }

    private void Load()
    {
        if (!File.Exists(_filePath))
        {
            return;
        }

        try
        {
            string json = File.ReadAllText(_filePath);
            List<Expense>? loaded = JsonSerializer.Deserialize<List<Expense>>(json);

            if (loaded != null)
            {
                _expenses = loaded;
            }
        }
        catch (JsonException)
        {
            Console.WriteLine("Expenses file could not be read. Starting with no expenses.");
        }
        catch (ArgumentException)
        {
            Console.WriteLine("Expenses file contains invalid data. Starting with no expenses.");
        }
    }
}