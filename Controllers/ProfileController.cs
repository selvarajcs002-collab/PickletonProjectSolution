using Microsoft.AspNetCore.Mvc;
using PickleonProjectSolution.Busineesslayer;
using PickleonProjectSolution.Profile.Model;
using PickleonProjectSolution.GetProfile;

namespace PickleonProjectSolution.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _profileService;
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(IProfileService profileService, ILogger<ProfileController> logger)
        {
            _profileService = profileService;
            _logger = logger;
        }

        /// <summary>
        /// Saves or updates the user profile data from the onboarding flow (Steps 1–5).
        /// POST /api/Profile/SaveOnboardingProfile
        /// </summary>
        [HttpPost("SaveOnboardingProfile")]
        public async Task<IActionResult> SaveOnboardingProfile([FromBody] OnboardingProfileRequest request)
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
                var response = await _profileService.SaveUserProfileAsync(request);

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
                _logger.LogError(ex, "Exception in SaveOnboardingProfile for UserId: {UserId}", request.UserId);
                return StatusCode(500, new ProfileSaveResponse { Status = 0, Message = "An internal server error occurred while saving the profile." });
            }
        }

        /// <summary>
        /// Creates a full profile for an existing Sign_up_id.
        /// POST /api/Profile/UpdateProfile
        /// </summary>
        [HttpPost("UpdateProfile")]
        public async Task<IActionResult> UpdateProfile([FromBody] FullProfileRequest request)
        {
            if (request == null)
                return BadRequest(new { error = "Request body is required." });

            if (request.Sign_up_id <= 0)
                return BadRequest(new { error = "Sign_up_id is required and must be greater than 0." });

            var created = await _profileService.CreateFullProfileAsync(request);

            return CreatedAtAction(nameof(GetProfileByUserId), new { userId = created.Sign_up_id }, created);
        }

        /// <summary>
        /// Retrieves a user's full profile by their UserId.
        /// Fetches from UserProfiles table (main), with LEFT JOINs on
        /// PlayingHistory, NotableTournaments, user_profile_images, user_additional_images.
        /// All joins use the user_id column.
        /// GET /api/Profile/GetProfileByUserId/{userId}
        /// </summary>
        /// <param name="userId">The UserId from the Login response.</param>
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetProfileByUserId(int userId)
        {
            if (userId <= 0)
            {
                return BadRequest(new { error = "userId is required and must be greater than 0." });
            }

            try
            {
                GetProfileResponse? profile = await _profileService.GetFullProfileByUserId(userId);

                if (profile == null)
                {
                    return NotFound(new { error = $"No profile found for UserId: {userId}" });
                }

                return Ok(profile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in GetProfileByUserId for UserId: {UserId}", userId);
                return StatusCode(500, new { error = "An internal server error occurred while fetching the profile." });
            }
        }
    }
}
