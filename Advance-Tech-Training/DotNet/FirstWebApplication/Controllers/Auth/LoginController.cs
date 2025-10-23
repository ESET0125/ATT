using System.Diagnostics.Contracts;
using FirstWebApplication.Data.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstWebApplication.Controllers.Auth
{
    [ApiController]
    [Route("api/controller")]
    public class LoginController : ControllerBase
    {
        private readonly WebAppDBContext _dbContext;

        public LoginController(WebAppDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
            {
                return Unauthorized("Invalid Email or Password");
            }

            Boolean isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);
            if (!isPasswordValid)
            {
                return Unauthorized("Invalid Email or Password");
            }

            return Ok(new
            {
                message = "Login Successfull",
                userID = user.UserId,
                name  = user.Name,
                email = user.Email
            });

        }
    }
}