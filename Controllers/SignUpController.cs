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
        private readonly AuthService _authService;

        public SignUpController(IUserService userService, IConfiguration configuration, Client supabase, AuthService authService)
        {
            _userService = userService;
            _configuration = configuration;
            _supabase = supabase;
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
    }

}