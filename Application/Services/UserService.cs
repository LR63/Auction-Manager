using Domain.Models;
using Domain.Repositories;

using Infrastructure.Persistence;

namespace Application.Services;

public class UserService(IUserRepository repository, AuctionDbContext context)
{
    public Task<User?> GetUserByIdAsync(int userId)
    {
        return repository.GetUserByIdAsync(userId);
    }

    public Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return repository.GetAllUsersAsync();
    }

    public async Task CreateUserAsync(User user)
    {
        await repository.InsertUserAsync(user);
        await context.SaveChangesAsync();
    }

    public async Task UpdateUserAsync(int userId, User user)
    {
        await repository.UpdateUserAsync(userId, user);
        await context.SaveChangesAsync();
    }

    public async Task DeleteUserAsync(int userId)
    {
        await repository.DeleteUserAsync(userId);
        await context.SaveChangesAsync();
    }
}