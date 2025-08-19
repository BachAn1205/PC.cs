namespace Ecommerce.Models
{
    public class SoldProduct
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int Quantity { get; set; }
        public double TotalPrice { get; set; }
        public DateTime SoldDate { get; set; } = DateTime.Now;

        
    }
}
