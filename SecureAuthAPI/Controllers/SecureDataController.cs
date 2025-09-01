using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace SecureAuthAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/secure-data")]
    public class SecureDataController : ControllerBase
    {
        private readonly ILogger<SecureDataController> _logger;

        public SecureDataController(ILogger<SecureDataController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetSecureData()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            
            _logger.LogInformation("Secure data accessed by user {UserId} ({UserEmail})", userId, userEmail);

            return Ok(new
            {
                message = "Secure data accessed successfully.",
                data = new
                {
                    user_id = userId,
                    secure_info = "This is some sensitive user data.",
                    timestamp = DateTime.UtcNow
                }
            });
        }
    }

    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly ILogger<AdminController> _logger;

        public AdminController(ILogger<AdminController> logger)
        {
            _logger = logger;
        }

        [HttpGet("dashboard")]
        public IActionResult GetAdminDashboard()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            
            _logger.LogInformation("Admin dashboard accessed by admin user {UserId} ({UserEmail})", userId, userEmail);

            return Ok(new
            {
                message = "Welcome to the admin dashboard!",
                admin_info = new
                {
                    user_id = userId,
                    email = userEmail,
                    access_level = "Admin",
                    server_status = "All systems operational",
                    user_count = 42, // In a real app, this would come from your database
                    last_updated = DateTime.UtcNow
                }
            });
        }
    }
}
