using Domain.Models;
using Domain.Repositories;

using Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository(AuctionDbContext context) : IUserRepository
{
    public async Task<User?> GetUserByIdAsync(int userId)
    {
        return await context.Users.FirstOrDefaultAsync(u => u.Id == userId)
        ?? throw new InvalidOperationException($"User with ID {userId} not found.");
    }
    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await context.Users.AsNoTracking().ToListAsync();
    }
    public async Task InsertUserAsync(User user)
    {
        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();
    }
    public async Task UpdateUserAsync(int userId, User user)
    {
        User existingUser = await context.Users.FirstOrDefaultAsync(u => u.Id == userId)
        ?? throw new InvalidOperationException($"User with ID {userId} not found.");

        existingUser.ChangeName(user.Name);
        existingUser.ChangeEmail(user.Email);
        existingUser.ChangePassword(user.Password);
        // "existingUser.Money = user.Money;"
        // This line is commented as a user should not be able to change its money simply by updating its profile
        // Only winning an auction should remove their money
        // And creating a special method to add money to their account

        await context.SaveChangesAsync();
    }
    public async Task DeleteUserAsync(int userId)
    {
        User user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId)
        ?? throw new InvalidOperationException($"User with ID {userId} not found.");

        context.Users.Remove(user);
        await context.SaveChangesAsync();
    }
}