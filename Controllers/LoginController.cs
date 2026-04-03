using Microsoft.AspNetCore.Mvc;
using PickleonProjectSolution.Busineesslayer;
using PickleonProjectSolution.Profile.Model;
using PickleonProjectSolution.Profile.GetProfileModel;

namespace PickleonProjectSolution.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly AuthService _authService;

        public LoginController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Email_Id))
                return BadRequest(new { message = "Email and Password are required." });

            var result = _authService.ValidateLogin(request.Email_Id, request.Password);

            if (result.Status == 1)
            {
                return Ok(new
                {
                    userId = result.UserId,
                    status = result.Status,
                    message = result.Message
                });
            }
            else
            {
                return Unauthorized(new
                {
                    userId = (int?)null,
                    status = result.Status,
                    message = result.Message
                });
            }
        }
    }
}
