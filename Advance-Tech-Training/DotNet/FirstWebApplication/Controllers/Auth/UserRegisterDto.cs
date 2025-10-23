
namespace FirstWebApplication.Controllers.Auth
{
    public class UserRegisterDto
    {
        public string Email { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; }
    }
}