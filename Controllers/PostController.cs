using Microsoft.AspNetCore.Mvc;
using PickleonProjectSolution.Busineesslayer;
using PickleonProjectSolution.Post.Models;

namespace PickleonProjectSolution.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly IPostService _postService;

        public PostController(IPostService postService)
        {
            _postService = postService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreatePost([FromBody] StandardPostCreateRequest request)
        {
            var result = await _postService.CreatePostAsync(request);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("question")]
        public async Task<IActionResult> CreateQuestion([FromBody] QuestionCreateRequest request)
        {
            var result = await _postService.CreateQuestionAsync(request);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("appreciation")]
        public async Task<IActionResult> CreateAppreciation([FromBody] AppreciationCreateRequest request)
        {
            var result = await _postService.CreateAppreciationAsync(request);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
    }
}
