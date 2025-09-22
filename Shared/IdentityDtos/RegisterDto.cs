using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.IdentityDtos
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Display Name is required")]
        [StringLength(50, ErrorMessage = "Display Name must be less than 50 characters")]
        public string DisplayName { get; set; } = default!;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone Number is required")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        public string PhoneNumber { get; set; } = default!;

        [Required(ErrorMessage = "Username is required")]
        [StringLength(30, ErrorMessage = "Username must be less than 30 characters")]
        public string UserName { get; set; } = default!;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(20, MinimumLength = 6,
            ErrorMessage = "Password must be between 6 and 20 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = default!;
    }
}
