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

        /// <summary>Create a regular text/media post.</summary>
        /// <param name="request">Post content, mediaUrl, userId, visibility.</param>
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

        /// <summary>Post a Q&amp;A question to the community feed.</summary>
        /// <param name="request">Question text, userId, visibility.</param>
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



        /// <summary>
        /// Unified community feed — returns Posts, Questions, and Appreciations ordered by pinned then date.
        /// </summary>
        /// <param name="postId">Optional — fetch a single post by ID.</param>
        /// <param name="userId">Optional — filter feed to a specific user's posts.</param>
        /// <param name="requestingUserId">The logged-in user ID — used to populate isLikedByMe, isPinnedByMe flags.</param>
        [HttpGet("feed")]
        public async Task<IActionResult> GetPosts(
            [FromQuery] int? postId = null,
            [FromQuery] int? userId = null,
            [FromQuery] int? requestingUserId = null)
        {
            var result = await _postService.GetPostsAsync(postId, userId, requestingUserId);
            if (result.Success) return Ok(result);
            return StatusCode(500, result);
        }

        /// <summary>Toggle like on a post or question. Returns updated like count and isLiked state.</summary>
        [HttpPost("like")]
        public async Task<IActionResult> ToggleLike([FromBody] PostInteractionRequest request)
        {
            var result = await _postService.ToggleLikeAsync(request.PostId, request.UserId, request.PostType);
            return Ok(result);
        }

        /// <summary>Hide a post from the requesting user's feed. Does not delete it globally.</summary>
        [HttpPost("hide")]
        public async Task<IActionResult> HidePost([FromBody] PostInteractionRequest request)
        {
            var result = await _postService.HidePostAsync(request.PostId, request.UserId, request.PostType);
            return Ok(result);
        }

        /// <summary>Edit the content or visibility of an existing post owned by the requesting user.</summary>
        [HttpPut("update")]
        public async Task<IActionResult> UpdatePost([FromBody] UpdatePostRequest request)
        {
            var result = await _postService.UpdatePostAsync(request);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }

        /// <summary>Hard-delete a post. Only the post owner can delete their own post.</summary>
        [HttpPost("delete")]
        public async Task<IActionResult> DeletePost([FromBody] PostInteractionRequest request)
        {
            var result = await _postService.DeletePostAsync(request.PostId, request.UserId, request.PostType);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }

        /// <summary>Toggle pin on a post — pinned posts float to the top of the requesting user's feed.</summary>
        [HttpPost("pin")]
        public async Task<IActionResult> PinPost([FromBody] PostInteractionRequest request)
        {
            var result = await _postService.PinPostAsync(request.PostId, request.UserId, request.PostType);
            return Ok(result);
        }

        /// <summary>Add a comment to a regular post.</summary>
        /// <param name="request">{ postId, userId, commentText }</param>
        [HttpPost("comment")]
        public async Task<IActionResult> AddComment([FromBody] AddCommentRequest request)
        {
            var result = await _postService.AddCommentAsync(request);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }

        /// <summary>Get all comments for a post, ordered oldest first.</summary>
        /// <param name="postId">The post ID.</param>
        /// <param name="postType">POST (default) or QUESTION.</param>
        [HttpGet("comments/{postId}")]
        public async Task<IActionResult> GetComments(int postId, [FromQuery] string postType = "POST")
        {
            var comments = await _postService.GetCommentsAsync(postId, postType);
            return Ok(new { success = true, data = comments });
        }

        /// <summary>Submit an answer to a Q&amp;A question in the community feed.</summary>
        /// <param name="request">{ questionId, userId, answerText }</param>
        [HttpPost("answer")]
        public async Task<IActionResult> AddAnswer([FromBody] AddAnswerRequest request)
        {
            var result = await _postService.AddAnswerAsync(request);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }

        /// <summary>Get all community answers for a Q&amp;A question, ordered oldest first.</summary>
        /// <param name="questionId">The question ID from the feed.</param>
        [HttpGet("answers/{questionId}")]
        public async Task<IActionResult> GetAnswers(int questionId)
        {
            var answers = await _postService.GetAnswersAsync(questionId);
            return Ok(new { success = true, data = answers });
        }

        /// <summary>Post a public Appreciation shout-out to another player.</summary>
        /// <param name="request">{ userId, targetUserId, message, visibility }</param>
        [HttpPost("appreciation")]
        public async Task<IActionResult> CreateAppreciation([FromBody] AppreciationCreateRequest request)
        {
            var result = await _postService.CreateAppreciationAsync(request);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }
    }
}
