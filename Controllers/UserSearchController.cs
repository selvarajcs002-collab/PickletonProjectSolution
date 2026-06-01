using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PickleonProjectSolution.Busineesslayer;
using PickleonProjectSolution.User.Models;

namespace PickleonProjectSolution.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserSearchController : ControllerBase
    {
        private readonly IUserSearchService _service;

        public UserSearchController(IUserSearchService service) => _service = service;

        /// <summary>
        /// Search players by full name. Returns up to 20 results with follow/connection state flags.
        /// </summary>
        /// <param name="q">Name fragment to search (minimum 2 characters recommended).</param>
        /// <param name="requestingUserId">Optional — when provided, enriches results with isFollowedByMe / isConnectedByMe.</param>
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string q, [FromQuery] int? requestingUserId)
        {
            if (string.IsNullOrWhiteSpace(q))
                return BadRequest(new { success = false, message = "Query cannot be empty" });

            var results = await _service.SearchUsersAsync(q, requestingUserId);
            return Ok(new { success = true, data = results });
        }

        /// <summary>
        /// View a player's full public profile (read-only). Includes stats, bio, and relationship flags.
        /// </summary>
        /// <param name="userId">Target player's UserId.</param>
        /// <param name="requestingUserId">Optional — populates isFollowedByMe / isConnectedByMe.</param>
        [HttpGet("profile/{userId}")]
        public async Task<IActionResult> GetProfile(int userId, [FromQuery] int? requestingUserId)
        {
            var profile = await _service.GetPublicProfileAsync(userId, requestingUserId);
            if (profile == null)
                return NotFound(new { success = false, message = "User not found" });

            return Ok(new { success = true, data = profile });
        }

        /// <summary>
        /// Perform a social action. mode: FOLLOW | UNFOLLOW | CONNECT.
        /// FOLLOW is instant. CONNECT sends a pending request (or cancels an existing one).
        /// Triggers a notification to the receiving user on success.
        /// </summary>
        [HttpPost("connect")]
        public async Task<IActionResult> ConnectionAction([FromBody] ConnectionActionRequest request)
        {
            var result = await _service.ConnectionActionAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>List all users who follow the specified player.</summary>
        [HttpGet("{userId}/followers")]
        public async Task<IActionResult> GetFollowers(int userId, [FromQuery] int? requestingUserId)
        {
            var results = await _service.GetUserListAsync(userId, requestingUserId, "GET_FOLLOWERS");
            return Ok(new { success = true, data = results });
        }

        /// <summary>List all players that the specified user is following.</summary>
        [HttpGet("{userId}/following")]
        public async Task<IActionResult> GetFollowing(int userId, [FromQuery] int? requestingUserId)
        {
            var results = await _service.GetUserListAsync(userId, requestingUserId, "GET_FOLLOWING");
            return Ok(new { success = true, data = results });
        }

        /// <summary>List all accepted connections for the specified player.</summary>
        [HttpGet("{userId}/connections")]
        public async Task<IActionResult> GetConnections(int userId, [FromQuery] int? requestingUserId)
        {
            var results = await _service.GetUserListAsync(userId, requestingUserId, "GET_CONNECTIONS");
            return Ok(new { success = true, data = results });
        }
    }
}
