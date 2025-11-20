//namespace eSmartMeter.Services
//{
//    public class IAuthService
//    {
//    }
//}

using eSmartMeter.Entities;
using eSmartMeter.Model;
using eSmartMeter.Entities;
using eSmartMeter.Models;

namespace AuthWebAPIDemo.Services
{
    public interface IAuthService
    {
        Task<TokenResponseDto?> LoginAsync(UserDto request);
        Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenRequestDto request);
        Task<User?> RegisterAsync(UserDto request);
    }
}