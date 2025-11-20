//namespace eSmartMeter.Models
//{
//    public class UserDto
//    {
//    }
//}

namespace eSmartMeter.Model
{
    // we don't to store it anywhere, it just to send the data to our API
    public class UserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

    }
}