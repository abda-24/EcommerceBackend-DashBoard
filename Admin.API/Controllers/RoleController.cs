
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Persistence.Data;
using DomainLayer.Models.IdentityModule;

namespace Admin.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public RoleController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: api/Role/all
        [HttpGet("all")]
        public IActionResult GetRoles()
        {
            return Ok(new[] { "Admin", "SuperAdmin", "Manager", "Viewer" });
        }

        // POST: api/Role/assign
        [HttpPost("assign")]
        public async Task<ActionResult> AssignRole(string userId, string role)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound("User not found");

            if (!await _roleManager.RoleExistsAsync(role))
                return BadRequest("Role does not exist");

            await _userManager.AddToRoleAsync(user, role);
            return Ok($"Role {role} assigned to user {user.UserName}");
        }
    }
}