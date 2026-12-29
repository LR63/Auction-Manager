using Domain.Models;
using Domain.Repositories;

namespace Application.Services;

public class UserService(IUserRepository userRepository)
{
    public Task<User?> GetUserByIdAsync(int userId)
    {
        return userRepository.GetUserByIdAsync(userId);
    }

    public Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return userRepository.GetAllUsersAsync();
    }

    public async Task CreateUserAsync(User user)
    {
        await userRepository.InsertUserAsync(user);
    }

    public async Task UpdateUserAsync(int userId, User user)
    {
        await userRepository.UpdateUserAsync(userId, user);
    }

    public async Task DeleteUserAsync(int userId)
    {
        await userRepository.DeleteUserAsync(userId);
    }
}