using Ecommerce.Data;
using Ecommerce.Models;
using Ecommerce.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrdersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] OrderDTO orderDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Tìm user bằng email (nếu có user đăng nhập)
            var user = await _userManager.FindByEmailAsync(orderDto.Email);

            // Tạo địa chỉ giao hàng
            var address = new Address
            {
                AddressLine = orderDto.Address,
                City = orderDto.City,
                ZipCode = orderDto.ZipCode,
                FirstName = orderDto.FirstName,
                LastName = orderDto.LastName,
                UserId = user?.Id
            };

            _context.Addresses.Add(address);
            await _context.SaveChangesAsync();

            // Tạo đơn hàng
            var order = new Order
            {
                UserId = user?.Id,
                AddressId = address.Id,
                Amount = orderDto.Total,
                PaymentMethod = orderDto.PaymentMethod,
                Status = "pending",
                CreatedAt = DateTime.Now
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Thêm sản phẩm vào đơn hàng
            foreach (var item in orderDto.Items)
            {
                var orderProduct = new OrderProduct
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Qty = item.Quantity,
                    Price = item.Price
                };
                _context.OrderProducts.Add(orderProduct);
            }
            if (order.Status == "Successful")
            {
                foreach (var item in orderDto.Items)
                {
                    var soldProduct = new SoldProduct
                    {
                        ProductId = item.ProductId,
                        OrderId = order.Id,
                        Quantity = item.Quantity,
                        TotalPrice = item.Price * item.Quantity,
                        SoldDate = DateTime.Now
                    };
                    _context.SoldProducts.Add(soldProduct);
                }
            }

            await _context.SaveChangesAsync();


            await _context.SaveChangesAsync();

            return Ok(new { success = true, orderId = order.Id });
        }
        // GET: api/Orders
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _context.Orders
                .Include(x => x.OrderProducts)
                .ToListAsync();
            return Ok(orders);
        }

        // GET: api/Orders/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderDetails(int id)
        {
            var order = await _context.Orders
                .Include(x => x.OrderProducts)
                    .ThenInclude(op => op.Product)
                .Include(x => x.Address)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }
    }
}
