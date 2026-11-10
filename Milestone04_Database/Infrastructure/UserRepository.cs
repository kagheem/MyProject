using Milestone04_Database.Domain;

namespace Milestone04_Database.Infrastructure;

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

    // The database now chooses the Id itself (an identity column),
    // so we return 0 and SQL Server replaces it with the real number.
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