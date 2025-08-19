using Ecommerce.Data;
using Ecommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: api/Cart
        [HttpGet]
        public async Task<IActionResult> GetCartItems()
        {
            var currentUser = await _userManager.GetUserAsync(HttpContext.User);
            if (currentUser == null)
            {
                return Unauthorized("Người dùng chưa đăng nhập.");
            }

            var cartItems = await _context.Carts
                .Include(x => x.Product)
                .Where(x => x.UserId == currentUser.Id)
                .ToListAsync();

            double totalCost = cartItems.Sum(item => item.Product.Price * item.Qty);
            return Ok(new { Items = cartItems, TotalCost = totalCost });
        }

        [HttpPost("SyncCart")]
        public async Task<IActionResult> SyncCart([FromBody] SyncCartDto model)
        {
            var currentUser = await _userManager.GetUserAsync(HttpContext.User);
            if (currentUser == null)
            {
                return Unauthorized("Người dùng chưa đăng nhập.");
            }

            // Xóa giỏ hàng cũ
            var existingCart = await _context.Carts
                .Where(x => x.UserId == currentUser.Id)
                .ToListAsync();
            _context.Carts.RemoveRange(existingCart);

            // Thêm giỏ hàng mới
            foreach (var item in model.Items)
            {
                var cartItem = new Cart
                {
                    ProductId = item.ProductId,
                    Qty = item.Quantity,
                    UserId = currentUser.Id
                };
                _context.Carts.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Đồng bộ giỏ hàng thành công!" });
        }

        public class SyncCartDto
        {
            public List<CartItemDto> Items { get; set; }
        }

        public class CartItemDto
        {
            public int ProductId { get; set; }
            public int Quantity { get; set; }
        }


        // PUT: api/Cart/UpdateQty?productId=1&qty=2
        [HttpPut("UpdateQty")]
        public async Task<IActionResult> UpdateQty(int productId, int qty)
        {
            var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == productId);
            if (product == null)
            {
                return BadRequest("Invalid product.");
            }

            var currentUser = await _userManager.GetUserAsync(HttpContext.User);
            var cartItem = await _context.Carts.FirstOrDefaultAsync(x => x.UserId == currentUser.Id && x.ProductId == productId);
            if (cartItem == null)
            {
                return BadRequest("Cart item not found.");
            }

            cartItem.Qty = qty;
            _context.Carts.Update(cartItem);
            await _context.SaveChangesAsync();

            return Ok(cartItem);
        }

        // POST: api/Cart/AddToCart?productId=1&qty=1
        [HttpPost("AddToCart")]
        public async Task<IActionResult> AddToCart(int productId, int qty = 1)
        {
            var currentUser = await _userManager.GetUserAsync(HttpContext.User);
            var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == productId);
            if (product == null)
            {
                return BadRequest("Invalid product.");
            }

            // Kiểm tra nếu sản phẩm đã tồn tại trong giỏ thì cập nhật số lượng
            var cartItem = await _context.Carts.FirstOrDefaultAsync(x => x.UserId == currentUser.Id && x.ProductId == productId);
            if (cartItem != null)
            {
                cartItem.Qty += qty;
                _context.Carts.Update(cartItem);
            }
            else
            {
                cartItem = new Cart { ProductId = productId, Qty = qty, UserId = currentUser.Id };
                _context.Carts.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            return Ok(cartItem);
        }

        // DELETE: api/Cart/Remove/5
        [HttpDelete("Remove/{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var cartItem = await _context.Carts.FindAsync(id);
            if (cartItem == null)
            {
                return BadRequest("Cart item not found.");
            }

            _context.Carts.Remove(cartItem);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Cart item removed successfully." });
        }
    }
}
