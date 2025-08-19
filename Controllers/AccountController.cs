using Ecommerce.Models;
using Ecommerce.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers
{
    [ApiController]
    [Route("Account")]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.Phone,
                FirstName = model.FullName,
                LastName = "" // Nếu muốn tách tên, xử lý thêm
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                return Ok(new { success = true, message = "Đăng ký thành công" });
            }

            var errors = result.Errors.Select(e => e.Description).ToList();
            return BadRequest(new { success = false, message = string.Join(", ", errors) });
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return Unauthorized(new { message = "Tài khoản không tồn tại." });

            var isValid = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!isValid)
                return Unauthorized(new { message = "Sai mật khẩu." });

            return Ok(new
            {
                message = "Đăng nhập thành công!",
                email = user.Email,
                fullName = user.FirstName + " " + user.LastName,
                phone = user.PhoneNumber
            });
        }


    }
}
