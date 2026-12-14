using FinalProject_ExpenseTracker.Domain;

namespace FinalProject_ExpenseTracker.Infrastructure;

public class UserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public List<User> GetAll()
    {
        return _db.Users.ToList();
    }

    public User? FindByUsername(string username)
    {
        return _db.Users.FirstOrDefault(u => u.Username == username);
    }

    public int GetNextId()
    {
        return 0;
    }

    public void Add(User user)
    {
        _db.Users.Add(user);
        _db.SaveChanges();
    }
}