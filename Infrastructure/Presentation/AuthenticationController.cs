using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction;
using Shared.IdentityDtos;
using System.Security.Claims;

namespace Presentation
{
    public class AuthenticationController(IServiceManger _serviceManger):BaseController
    {
        
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
       

            var result = await _serviceManger.AuthenticationServices.LoginAsync(loginDto);
            return Ok(result);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
        
            var result = await _serviceManger.AuthenticationServices.RegisterAsync(registerDto);
            return Ok(result);
        }


       
        [HttpGet("CheckEmail")]
        public async Task<ActionResult<bool>> CheckEmail(string email)
        {
            var result = await _serviceManger.AuthenticationServices.CheckEmailAsync(email);
            return Ok(result);
        }
        //Get Curent User
        [Authorize]
        [HttpGet("CurentUser")]
        public async Task<ActionResult<UserDto>> GetCurentUser(string email)
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var AppUser = await _serviceManger.AuthenticationServices.GetCurentUserAsync(email);
            return Ok(AppUser);
        }


        [Authorize]
        [HttpGet("Address")]
        public async Task<ActionResult<AddressDto>> GetCurentUserAddress()
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var Address = await _serviceManger.AuthenticationServices.GetCurentUserAddressAsync(Email);
            return Ok(Address);
        }

        //Update
        [Authorize]
        [HttpPut("Address")]
        public async Task<ActionResult<AddressDto>> UpdateCurentUserAddress(AddressDto addressDto)
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);

            var updatedAddress = await _serviceManger.AuthenticationServices.UpdateCurentUserAddressAsync(Email, addressDto);
            return Ok(updatedAddress);
        }


        [HttpPost("forgot-password")]
        public async Task<ActionResult<ForgotPasswordResponseDto>> ForgotPassword( ForgotPasswordDto model)
        {
            var User = await _serviceManger.AuthenticationServices.ForgotPasswordAsync(model.Email);

            return Ok(new ForgotPasswordResponseDto
            {
                Success = User.Success,
                Message = User.Message,
                Token = User.Token
                
                
            });
        }
        [HttpPost("reset-password")]
        public async Task<ActionResult<ForgotPasswordResponseDto>> ResetPassword([FromBody] ResetPasswordDto model)
        {
            var result = await _serviceManger.AuthenticationServices.ResetPasswordAsync(
                model.Email,
                model.Token,
                model.NewPassword
            );

            return Ok(new ForgotPasswordResponseDto
            {
                Success = result.Success,
                Message = result.Message,
                Token = result.Token 
            });
        }


    }

}

