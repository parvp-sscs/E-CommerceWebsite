
using E_CommerceWebsite.Core.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_CommerceWebsite.Infrastructure.Implementation
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        // Foreign Key
        public int OrderId { get; set; }

        [Required]
        public string PaymentMethod { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public string Status { get; set; }

        // Navigation Property
        [ForeignKey("OrderId")]
        public Order Order { get; set; }

    }
}
