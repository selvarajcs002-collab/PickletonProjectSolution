using Microsoft.AspNetCore.Mvc;
using PickleonProjectSolution.Busineesslayer;
using PickleonProjectSolution.Profile.Model;

namespace PickleonProjectSolution.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(IUserService userService, ILogger<ProfileController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// Saves or updates the user profile data from the onboarding flow (Steps 1–5).
        /// </summary>
        /// <param name="request">The combined onboarding data JSON.</param>
        /// <returns>Status and message.</returns>
        [HttpPost("save")]
        public async Task<IActionResult> SaveProfile([FromBody] OnboardingProfileRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ProfileSaveResponse { Status = 0, Message = "Invalid request data. Ensure the JSON structure is correct." });
            }

            if (request.UserId <= 0)
            {
                return BadRequest(new ProfileSaveResponse { Status = 0, Message = "UserId is required and must be greater than 0." });
            }

            try
            {
                var response = await _userService.SaveUserProfileAsync(request);
                
                if (response.Status == 1)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in SaveProfile for UserId: {UserId}", request.UserId);
                return StatusCode(500, new ProfileSaveResponse { Status = 0, Message = "An internal server error occurred while saving the profile." });
            }
        }
    }
}
