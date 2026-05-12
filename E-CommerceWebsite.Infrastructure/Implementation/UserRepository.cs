using E_CommerceWebsite.Core.Domain.Interface;
using E_CommerceWebsite.Core.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceWebsite.Infrastructure.Implementation
{
    public class UserRepository : IUserRepository
    {
        private readonly AssignmentDbContext _context;

        public UserRepository(AssignmentDbContext dbContext)
        {
            _context = dbContext;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<User>> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                                 .Where(u => u.Email == email)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<User>> GetUserByIdAsync(int id)
        {
            return await _context.Users
                                 .Where(u => u.Id == id)
                                 .ToListAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}