using E_CommerceWebsite.Core.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_CommerceWebsite.Core.Domain.Interface
{
    public interface IUserRepository
    {
            Task<IEnumerable<User>> GetUserByIdAsync(int id);
            Task<IEnumerable<User>> GetUserByEmailAsync(string email);
            Task AddUserAsync(User user);
            Task UpdateUserAsync(User user);
            Task DeleteUserAsync(int id);
        Task<IEnumerable<User>> GetAllUsersAsync();
    }
}
