
using FirstWebApplication.Data.Context;
using FirstWebApplication.Data.Entities.Base;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace FirstWebApplication.Controllers.Auth
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationController : ControllerBase
    {
        private readonly WebAppDBContext _dbContext;

        public RegistrationController(WebAppDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> Register(UserRegisterDto dto)
        {

            if (await _dbContext.Users.AnyAsync(u => u.Email == dto.Email))
                return BadRequest("Email already exists.");


            // hash the password
            string hashedPassword = HashPassword(dto.Password);

            var newUser = new User
            {
                Name = dto.Name,
                Age = dto.Age,
                Email = dto.Email,
                Phone = dto.Phone,
                Password = hashedPassword,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                StartTime = DateTime.Now

            };
            _dbContext.Users.Add(newUser);
            await _dbContext.SaveChangesAsync();

            return Ok(new { message = "Registration successful", userId = newUser.UserId });


        }
        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        // Get all users
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _dbContext.Users.ToListAsync();

            // You should NOT return password hashes in real-world APIs
            var result = users.Select(u => new
            {
                u.UserId,
                u.Name,
                u.Email,
                u.Age,
                u.Phone,
                u.DateOfBirth,
                u.Gender,
                u.StartTime
            });

            return Ok(result);
        }

    }
}
