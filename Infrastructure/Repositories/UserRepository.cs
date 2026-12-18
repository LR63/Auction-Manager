using Domain.Models;
using Domain.Repositories;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    public Task<User?> GetUserByIdAsync(int userId)
    {
        return Task.FromResult<User?>(null);
    }
    public Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return Task.FromResult<IEnumerable<User>>([]);
    }
    public Task InsertUserAsync(User user)
    {
        return Task.CompletedTask;
    }
    public Task UpdateUserAsync(int userId, User user)
    {
        return Task.CompletedTask;
    }
    public Task DeleteUserAsync(int userId)
    {
        return Task.CompletedTask;
    }
}