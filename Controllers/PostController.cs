using Microsoft.AspNetCore.Mvc;
using PickleonProjectSolution.Busineesslayer;
using PickleonProjectSolution.Post.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PickleonProjectSolution.Controllers
{
    [ApiController]
    [Route("api")]
    public class PostController : ControllerBase
    {
        private readonly IPostService _postService;

        public PostController(IPostService postService)
        {
            _postService = postService;
        }

        [HttpPost("posts")]
        public async Task<IActionResult> CreatePost([FromBody] PostCreateRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.Failure("Validation failed", ModelState));

            var result = await _postService.CreatePostAsync(request);
            return result.Status == 1 ? Ok(result) : BadRequest(result);
        }

        [HttpPut("posts/{postId}")]
        public async Task<IActionResult> UpdatePost(int postId, [FromBody] PostUpdateRequest request)
        {
            if (postId != request.PostId)
                return BadRequest(ApiResponse<PostResponse>.Failure("PostId in route and body do not match."));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.Failure("Validation failed", ModelState));

            var result = await _postService.UpdatePostAsync(request);
            return result.Status == 1 ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("posts/{postId}")]
        public async Task<IActionResult> DeletePost(int postId, [FromQuery] int userId)
        {
            if (postId <= 0 || userId <= 0)
                return BadRequest(ApiResponse<PostResponse>.Failure("Invalid PostId or UserId"));

            var result = await _postService.DeletePostAsync(postId, userId);
            return result.Status == 1 ? Ok(result) : BadRequest(result);
        }

        [HttpGet("posts")]
        public async Task<IActionResult> GetAllPosts()
        {
            var result = await _postService.GetPostsAsync(null, null);
            return result.Status == 1 ? Ok(result) : BadRequest(result);
        }

        [HttpGet("posts/{postId}")]
        public async Task<IActionResult> GetPostById(int postId)
        {
            var result = await _postService.GetPostsAsync(postId, null);
            return result.Status == 1 ? Ok(result) : BadRequest(result);
        }

        [HttpGet("users/{userId}/posts")]
        public async Task<IActionResult> GetPostsByUser(int userId)
        {
            var result = await _postService.GetPostsAsync(null, userId);
            return result.Status == 1 ? Ok(result) : BadRequest(result);
        }
    }
}
