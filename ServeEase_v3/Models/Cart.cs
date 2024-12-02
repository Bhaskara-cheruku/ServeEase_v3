using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ServeEase_v3.Models
{
    public class Cart
    {
        public int Id { get; set; } // Primary Key
        public string UserId { get; set; } // Foreign Key (Identity User)
        public int ServiceId { get; set; } // Foreign Key (Service)
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; } // Quantity of the service in the cart
        public DateTime AddedDate { get; set; } // When the item was added

        public Service service { get; set; }
        public DateTime ServiceDate { get; set; }

    }
}
