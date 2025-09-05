using Microsoft.EntityFrameworkCore;
using UserApi.Common;
using UserApi.Entities;
using UserApi.Infrastructure.Data;
namespace UserApi.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        public UserRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<User> CreateUserAsync(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return user;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null) return false;

            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
            return user;
        }

        public async Task<PagedResult<User>> GetUsersAsync(int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _db.Users.AsQueryable();
            var totalItems = await query.CountAsync();
            
            var users = await query
                .OrderBy(u => u.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<User>(users, totalItems, page, pageSize);


            /*if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            IQueryable<User> query = _db.Users.AsNoTracking().OrderBy(u => u.Username);

            int totalCount = query.Count();

            var items = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList(); // executed with OFFSET/FETCH in SQL

            return new PagedResult<User>(items, totalCount, page, pageSize);*/

        }

        public async Task<bool> UpdateUserAsync(int id, User user)
        {
            var existing = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (existing == null) return false;

            existing.Username = user.Username;
            existing.Mail = user.Mail;
            existing.PhoneNumber = user.PhoneNumber;
            existing.SkillsetsCsv = user.SkillsetsCsv;
            existing.Hobby = user.Hobby;

            await _db.SaveChangesAsync();
            return true;
        }
    }
}
