using Users.Domain;

namespace Users.Application;

public interface IUserRepository
{
    Task<IEnumerable<User?>> GetAllUsersAsync();
    Task<User?> GetUserByIdAsync(Guid id);
    Task CreateUserAsync(User user);
    Task UpdateUserByIdAsync(Guid id, User user);
    Task DeleteUserByIdAsync(Guid id);
}