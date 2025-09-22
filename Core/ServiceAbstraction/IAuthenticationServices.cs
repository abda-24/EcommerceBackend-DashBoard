using Shared.IdentityDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstraction
{
    public interface IAuthenticationServices
    {
        Task<UserDto>LoginAsync(LoginDto loginDto);
        Task<UserDto> RegisterAsync(RegisterDto registerDto);


        Task<bool> CheckEmailAsync (string email);
        Task<AddressDto> GetCurentUserAddressAsync(string email);
        Task<AddressDto> UpdateCurentUserAddressAsync(string email,AddressDto addressDto);
        Task<UserDto> GetCurentUserAsync(string email);
        Task<(bool Success, string Message, string Token)> ForgotPasswordAsync(string email);
        Task<(bool Success, string Message, string Token)> ResetPasswordAsync(string email, string token, string newPassword);



    }
}
