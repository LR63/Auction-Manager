using Domain.Models;
using Domain.Repositories;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    public Task<User?> GetUserByIdAsync(int userId)
    {
        return Task.FromResult<User?>(null);
        // TODO
    }
    public Task SaveUserAsync(User user)
    {
        return Task.CompletedTask;
        // TODO
    }
    public Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return Task.FromResult<IEnumerable<User>>([]);
        // TODO
    }
    public Task InsertUserAsync(User user)
    {
        return Task.CompletedTask;
        // TODO
    }
    public Task UpdateUserAsync(int userId, User user)
    {
        return Task.CompletedTask;
        // TODO
    }
    public Task DeleteUserAsync(int userId)
    {
        return Task.CompletedTask;
        // TODO
    }
}