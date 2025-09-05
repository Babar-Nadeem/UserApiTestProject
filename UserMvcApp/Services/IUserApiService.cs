using UserMvcApp.Models;

namespace UserMvcApp.Services
{
    public interface IUserApiService
    {
        Task<PagedResult<User>> GetUsersAsync(int page = 1, int pageSize = 10);
        Task<User?> GetUserByIdAsync(int id);
        Task<User?> CreateUserAsync(User user);
        Task<bool> UpdateUserAsync(int id, User user);
        Task<bool> DeleteUserAsync(int id);
    }
}
