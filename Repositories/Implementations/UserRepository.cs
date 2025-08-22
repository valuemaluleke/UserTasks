using Microsoft.EntityFrameworkCore;
using UsersTasksApi.Data;
using UsersTasksApi.Models;
using UsersTasksApi.Repositories.Interfaces;

namespace UsersTasksApi.Repositories.Implementations
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext db) : base(db) { }

        public async Task<User?> GetByUsernameAsync(string username) =>
            await _db.Users.FirstOrDefaultAsync(u => u.Username == username);

        public async Task<User?> GetByEmailAsync(string email) =>
            await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
    }
}
