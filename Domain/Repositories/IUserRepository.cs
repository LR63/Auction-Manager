using Domain.Models;

namespace Domain.Repositories;

public interface IUserRepository
{
    Task<User?> GetUserByIdAsync(int userId);
    Task SaveUserAsync(User user);
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task InsertUserAsync(User user);
    Task UpdateUserAsync(int userId, User user);
    Task DeleteUserAsync(int userId);
}