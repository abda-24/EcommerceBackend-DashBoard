using AutoMapper;
using DomainLayer.Exceptions;
using DomainLayer.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ServicesAbstraction;
using Shared.IdentityDtos;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Services
{
    public class AuthenticationServices(UserManager<ApplicationUser> _userManager, IMapper _mapper,IConfiguration _configuration) : IAuthenticationServices
    {
        public async Task<UserDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email) ?? throw new UserNotFoundException(loginDto.Email);

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!isPasswordValid)
                throw new UnauthorizedException();

            return new UserDto()
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = await CreateTokenAsync(user)
            };
        }

        private async Task<string> CreateTokenAsync(ApplicationUser user)
        {
            var claims = new List<Claim>()
            {
                new(ClaimTypes.Email, user.Email!),
                new(ClaimTypes.Name, user.UserName!),
                new(ClaimTypes.NameIdentifier, user.Id)
            };

            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            // ✅ Correct key name + Validation
            var secretKey = _configuration["JwtOptions:SecurityKey"];
            if (string.IsNullOrWhiteSpace(secretKey))
                throw new Exception("JWT SecurityKey is missing from configuration.");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtOptions:Issuer"],
                audience: _configuration["JwtOptions:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<UserDto> RegisterAsync(RegisterDto registerDto)
        {
            var user = new ApplicationUser()
            {
                DisplayName = registerDto.DisplayName,
                Email = registerDto.Email,
                PhoneNumber = registerDto.PhoneNumber,
                UserName = registerDto.UserName,
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                throw new BadRequestException(errors);
            }

            return new UserDto
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = await CreateTokenAsync(user)
            };
        }

        public async Task<AddressDto> GetCurentUserAddressAsync(string email)
        {
            var user = await _userManager.Users
           .Include(u => u.Address)
            .FirstOrDefaultAsync(u => u.Email == email)
             ?? throw new UserNotFoundException(email);
            if (user.Address is not null)
                return _mapper.Map<Address, AddressDto>(user.Address);
            throw new Addressnotfound(user.UserName);


        }

        public async Task<AddressDto> UpdateCurentUserAddressAsync(string email, AddressDto addressDto)
        {
            var user = await _userManager.Users
             .Include(u => u.Address)
              .FirstOrDefaultAsync(u => u.Email == email)
               ?? throw new UserNotFoundException(email);
            if (user.Address is not null)
            {
               user.Address.FirstName = addressDto.FirstName;
               user.Address.LastName = addressDto.LastName;
               user.Address.Street = addressDto.Street;
               user.Address.City = addressDto.City;
               user.Address.Country = addressDto.Country;
            }
            else
            {
                user.Address = _mapper.Map<AddressDto, Address>(addressDto);
            }


            await _userManager.UpdateAsync(user);
            return _mapper.Map<AddressDto>(user.Address);
        }

        public async Task<UserDto> GetCurentUserAsync(string email)
        {
            var User = await _userManager.FindByEmailAsync(email) ?? throw new UserNotFoundException(email);
            return new UserDto() { DisplayName = User.DisplayName, Email = User.Email, Token = await CreateTokenAsync(User) };
        }

        public async Task<bool> CheckEmailAsync(string email)
        {
           var User = await _userManager.FindByEmailAsync(email);
            return User is null;
        }

        public async Task<(bool Success, string Message, string Token)> ForgotPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                throw new UserNotFoundException(email);

            
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

           
            var resetLink = $"{email}&token={Uri.EscapeDataString(token)}";

            
            var emailMessage = new EmailMessage()
            {
                To = user.Email,
                Subject = "Elbannastore - Reset Your Password",
                Body = $"<h3>Elbannastore Password Reset</h3><p>Click the link below to reset your password:</p><p><a href='{resetLink}'>Reset Password</a></p>",

            };


            EmaillSettings.SendEmail(emailMessage);

            return (true, "Password reset link has been sent to your email.",token);
        }

        public async Task<(bool Success, string Message, string Token)> ResetPasswordAsync(string email, string token, string newPassword)
        {
           
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                throw new UserNotFoundException(email);

            
            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return (false, string.Join(", ", errors), token);
            }

           
            return (true, "Password has been reset successfully.", token);
        }

    }
}
