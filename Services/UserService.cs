using UserApi.Common;
using UserApi.Entities;
using UserApi.Infrastructure.Repositories;

namespace UserApi.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository) => _userRepository = userRepository;
       
        public async Task<User> CreateUserAsync(User user)
        {
           return await _userRepository.CreateUserAsync(user);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            return await _userRepository.DeleteUserAsync(id);
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _userRepository.GetUserByIdAsync(id);
        }

        public async Task<PagedResult<User>> GetUsersAsync(int page, int pageSize)
        {
            return await _userRepository.GetUsersAsync(page, pageSize);
        }

        public async Task<bool> UpdateUserAsync(int id, User user)
        {
            return await _userRepository.UpdateUserAsync(id,user);
        }
    }
}
