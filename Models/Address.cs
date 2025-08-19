using Microsoft.AspNetCore.Identity;

namespace Ecommerce.Models
{
    public class Address
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public string AddressLine { get; set; } // Sửa từ AddresssLine
        public string City { get; set; }
        public string ZipCode { get; set; }
        public string FirstName { get; set; } // Thêm trường họ
        public string LastName { get; set; } // Thêm trường tên
    }
}
