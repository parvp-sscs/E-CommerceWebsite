using E_CommerceWebsite.Core.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_CommerceWebSite.Application.Interface
{
    public interface IAddressService
    {
        Task<IEnumerable<Address>> GetAllAddresses();
        Task<Address> GetAddressById(int id);
        Task AddAddress(Address address);
        Task UpdateAddress(Address address);
        Task DeleteAddress(int id);
    }
}
