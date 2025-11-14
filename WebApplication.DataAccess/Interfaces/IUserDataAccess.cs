using WebApplication.DataAccess.Models;

namespace WebApplication.DataAccess.Interfaces;

public interface IUserDataAccess
{
    Task<User?> GetUserByName(string name);
    Task<User?> GetUserById(int id);
    Task<User> CreateUser(User user);
}