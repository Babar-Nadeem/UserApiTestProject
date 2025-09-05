
using UserApi.Common;
using UserApi.Entities;

namespace UserApi.Infrastructure.Repositories
{
    public interface IUserRepository 
    {
        Task<PagedResult<User>> GetUsersAsync(int page, int pageSize);
        Task<User?> GetUserByIdAsync(int id);
        Task<User> CreateUserAsync(User user);
        Task<bool> UpdateUserAsync(int id, User user);
        Task<bool> DeleteUserAsync(int id);
    }
}
