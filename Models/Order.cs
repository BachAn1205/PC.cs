using Microsoft.AspNetCore.Identity;
using Razorpay.Api;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int AddressId { get; set; }
        public Address Address { get; set; }
        public double Amount { get; set; }
        public string Status { get; set; } 
        public string PaymentMethod { get; set; } // Thêm trường phương thức thanh toán
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

        // Thêm các trường không lưu vào bảng nhưng cần cho view
        [NotMapped]
        public string CustomerName { get; set; }
        [NotMapped]
        public string Email { get; set; }
        [NotMapped]
        public string Phone { get; set; }
        public string? ReceiptImageUrl { get; set; }  // URL ảnh hóa đơn (nếu có)

    }
}
