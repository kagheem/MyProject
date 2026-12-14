using FinalProject_ExpenseTracker.Domain;
using FinalProject_ExpenseTracker.Infrastructure;

namespace FinalProject_ExpenseTracker.Application;

public class AdminService
{
    private readonly UserRepository _users;

    public AdminService(UserRepository users)
    {
        _users = users;
    }

    public List<User> GetAllUsers()
    {
        return _users.GetAll();
    }
}
