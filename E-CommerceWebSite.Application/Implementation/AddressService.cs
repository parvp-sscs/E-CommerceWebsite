using E_CommerceWebsite.Core.Domain.Interface;
using E_CommerceWebsite.Core.Domain.Models;
using E_CommerceWebSite.Application.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_CommerceWebSite.Application.Implementation
{
    public class AddressService : IAddressService
    {
        private readonly IAddressRepository _repository;

        public AddressService(IAddressRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Address>> GetAllAddresses()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Address> GetAddressById(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddAddress(Address address)
        {
            await _repository.AddAsync(address);
        }

        public async Task UpdateAddress(Address address)
        {
            await _repository.UpdateAsync(address);
        }

        public async Task DeleteAddress(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
