using System.Text.Json;
using Milestone03_LayeredConsole.Domain;

namespace Milestone03_LayeredConsole.Infrastructure;

public class UserRepository
{
    private readonly string _filePath;
    private List<User> _users = new List<User>();

    private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
    {
        WriteIndented = true
    };

    public UserRepository(string filePath)
    {
        _filePath = filePath;
        Load();
    }

    public List<User> GetAll()
    {
        return new List<User>(_users);
    }

    public User? FindByUsername(string username)
    {
        foreach (User user in _users)
        {
            if (string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase))
            {
                return user;
            }
        }

        return null;
    }

    public int GetNextId()
    {
        int maxId = 0;

        foreach (User user in _users)
        {
            if (user.Id > maxId)
            {
                maxId = user.Id;
            }
        }

        return maxId + 1;
    }

    public void Add(User user)
    {
        _users.Add(user);
        Save();
    }

    private void Save()
    {
        string json = JsonSerializer.Serialize(_users, JsonOptions);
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
            List<User>? loaded = JsonSerializer.Deserialize<List<User>>(json);

            if (loaded != null)
            {
                _users = loaded;
            }
        }
        catch (JsonException)
        {
            Console.WriteLine("Users file could not be read. Starting with no users.");
        }
        catch (ArgumentException)
        {
            Console.WriteLine("Users file contains invalid data. Starting with no users.");
        }
    }
}