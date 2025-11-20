//namespace eSmartMeter.Models
//{
//    public class RefreshTokenRequestDto
//    {
//    }
//}
namespace eSmartMeter.Model
{
    public class RefreshTokenRequestDto
    {
        public Guid UserId { get; set; }
        public string RefreshToken { get; set; } = string.Empty;
    }
}