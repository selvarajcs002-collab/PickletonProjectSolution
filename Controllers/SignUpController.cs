using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using PickleonProjectSolution.Busineesslayer;
using PickleonProjectSolution.GetProfile;
using PickleonProjectSolution.Profile.Model;
using PickleonProjectSolution.SignUp.Models.Request;
using PickleonProjectSolution.SignUp.Models.Response;
using Supabase;
using System;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace PickleonProjectSolution.Controllers
{
    [ApiController]
    [Route("api")]
    public class SignUpController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _configuration;
        private readonly Client _supabase;
        private readonly UserProfileImageService _userProfileImageService;
        private readonly AuthService _authService;

        public SignUpController(IUserService userService, IConfiguration configuration, Client supabase, UserProfileImageService userProfileImageService, AuthService authService)
        {
            _userService = userService;
            _configuration = configuration;
            _supabase = supabase;
            _userProfileImageService = userProfileImageService;
            _authService = authService;
        }

        /// <summary>
        /// Separate action method mounted at POST /api/signUp
        /// Expects JSON body: { "Email_Id": "...", "Password": "..." }
        /// Returns 201 Created with SignUpResponse JSON.
        /// </summary>
        [HttpPost("signUp")]
        public async Task<IActionResult> SignUp([FromBody] SignUpRequest request)
        {
            if (request == null)
                return BadRequest(new { error = "Request body is required." });

            if (string.IsNullOrWhiteSpace(request.Email_Id) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest(new { error = "Email_Id and Password are required." });

            var created = await _userService.CreateUserAsync(request);

            // Return 201 with Location header pointing to a conventional GET
            return CreatedAtAction(nameof(GetById), new { id = created.User_Id }, created);
        }

        /// <summary>
        /// Placeholder GET so CreatedAtAction has a valid route.
        /// Implement retrieval in IUserService/UserService when ready.
        /// </summary>
        [HttpGet("signUp/{id}")]
        public IActionResult GetById(string id)
        {
            return NotFound(new { error = "User retrieval not implemented." });

        }

        /// <summary>
        /// Creates a full profile for an existing Sign_up_id.
        /// POST /api/profile
        /// </summary>
        [HttpPost("profile")]
        public async Task<IActionResult> CreateProfile([FromBody] FullProfileRequest request)
        {
            if (request == null)
                return BadRequest(new { error = "Request body is required." });

            if (request.Sign_up_id <= 0)
                return BadRequest(new { error = "Sign_up_id is required and must be greater than 0." });

            var created = await _userService.CreateFullProfileAsync(request);

            return CreatedAtAction(nameof(GetProfileById), new { id = created.Sign_up_id }, created);
        }

        [HttpGet("profile/{id}")]
        public IActionResult GetProfileById(int id)
        {
            return NotFound(new { error = "Profile retrieval not implemented." });
        }

        /// <summary>
        /// New action: GET /api/profile?sign_up_id=1
        /// Calls sp_GetFullProfileBySignUpId and returns mapped profile DTO.
        /// Uses IUserService.GetFullProfileBySignUpId(long).
        /// </summary>
        [HttpGet("getprofile")]
        public async Task<IActionResult> GetProfile([FromQuery(Name = "sign_up_id")] long signUpId)
        {
            if (signUpId <= 0)
                return BadRequest(new { error = "sign_up_id query parameter is required and must be greater than 0." });

            var profile = await _userService.GetFullProfileBySignUpId(signUpId);
            if (profile == null)
                return NotFound(new { error = $"Profile not found for Sign_up_id {signUpId}." });

            return Ok(profile);
        }

        [HttpPost("upload-images")]
        public async Task<IActionResult> UploadImages(
                                                      long userId,
                                                      IFormFile profileImage,
                                                      IFormFile backgroundImage)
        {
            var result = await _userProfileImageService
                .UploadImages(userId, profileImage, backgroundImage);

            return Ok(result);
        }

        [HttpPost("upload-additional-images")]
        public async Task<IActionResult> UploadAdditionalImages(
                                                                long userId,
                                                                List<IFormFile> files)
        {
            if (files == null || files.Count == 0)
                return BadRequest("No files uploaded");

            var result = await _userProfileImageService
                .UploadAdditionalImages(userId, files);

            return Ok(result);
        }
    }

}