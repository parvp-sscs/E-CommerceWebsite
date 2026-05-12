using E_CommerceWebsite.Core.Domain.Interface;
using E_CommerceWebsite.Infrastructure.Implementation;
using E_CommerceWebSite.Application.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_CommerceWebSite.Application.Implementation
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;

        public PaymentService(IPaymentRepository paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }


        public async Task<IEnumerable<Payment>> GetAllPayments()
        {
            return await _paymentRepository.GetAllAsync();
        }

        public async Task<Payment> GetPaymentById(int id)
        {
            return await _paymentRepository.GetByIdAsync(id);
        }

        public async Task AddPayment(Payment payment)
        {
            await _paymentRepository.AddAsync(payment);
        }

        public async Task UpdatePayment(Payment payment)
        {
            await _paymentRepository.UpdateAsync(payment);
        }

        public async Task DeletePayment(int id)
        {
            await _paymentRepository.DeleteAsync(id);
        }
    }
}
