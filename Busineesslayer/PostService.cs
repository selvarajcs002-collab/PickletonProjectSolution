using PickleonProjectSolution.Post.Models;
using PickleonProjectSolution.Post.Repository;

namespace PickleonProjectSolution.Busineesslayer
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepository;

        public PostService(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }

        public async Task<PostStandardResponse> CreatePostAsync(StandardPostCreateRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.MediaUrl))
                {
                    return new PostStandardResponse { Success = false, Message = "Photo or Video is required for a standard post" };
                }

                var (postId, message) = await _postRepository.CreatePostAsync(request);
                
                if (postId.HasValue)
                {
                    return new PostStandardResponse { Success = true, Message = "Post created successfully", Data = new { PostId = postId } };
                }
                
                return new PostStandardResponse { Success = false, Message = message ?? "Failed to create post" };
            }
            catch (Exception ex)
            {
                return new PostStandardResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<PostStandardResponse> CreateQuestionAsync(QuestionCreateRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Question))
                {
                    return new PostStandardResponse { Success = false, Message = "Question text is required" };
                }

                var (postId, message) = await _postRepository.CreateQuestionAsync(request);

                if (postId.HasValue)
                {
                    return new PostStandardResponse { Success = true, Message = "Question posted successfully", Data = new { PostId = postId } };
                }

                return new PostStandardResponse { Success = false, Message = message ?? "Failed to post question" };
            }
            catch (Exception ex)
            {
                return new PostStandardResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }



        public async Task<PostStandardResponse> GetPostsAsync(int? postId = null, int? userId = null, int? requestingUserId = null)
        {
            try
            {
                var posts = await _postRepository.GetPostsAsync(postId, userId, requestingUserId);
                return new PostStandardResponse { Success = true, Message = "Posts retrieved successfully", Data = posts };
            }
            catch (Exception ex)
            {
                return new PostStandardResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<PostStandardResponse> DeletePostAsync(int postId, int userId, string postType = "POST")
        {
            try
            {
                var (_, message) = await _postRepository.DeletePostAsync(postId, userId, postType);
                var success = message?.Contains("successfully", StringComparison.OrdinalIgnoreCase) == true;
                return new PostStandardResponse { Success = success, Message = message ?? "Deleted" };
            }
            catch (Exception ex)
            {
                return new PostStandardResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<PostStandardResponse> UpdatePostAsync(UpdatePostRequest request)
        {
            try
            {
                var (_, message) = await _postRepository.UpdatePostAsync(request);
                var success = message?.Contains("successfully", StringComparison.OrdinalIgnoreCase) == true;
                return new PostStandardResponse { Success = success, Message = message ?? "Not updated" };
            }
            catch (Exception ex)
            {
                return new PostStandardResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<LikeResponse> ToggleLikeAsync(int postId, int userId, string postType = "POST")
        {
            try
            {
                var (isLiked, likeCount, message) = await _postRepository.ToggleLikeAsync(postId, userId, postType);
                return new LikeResponse { Success = true, Message = message, IsLiked = isLiked, LikeCount = likeCount };
            }
            catch (Exception ex)
            {
                return new LikeResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<PostStandardResponse> HidePostAsync(int postId, int userId, string postType = "POST")
        {
            try
            {
                var message = await _postRepository.HidePostAsync(postId, userId, postType);
                return new PostStandardResponse { Success = true, Message = message };
            }
            catch (Exception ex)
            {
                return new PostStandardResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<PostStandardResponse> PinPostAsync(int postId, int userId, string postType = "POST")
        {
            try
            {
                var message = await _postRepository.PinPostAsync(postId, userId, postType);
                return new PostStandardResponse { Success = true, Message = message };
            }
            catch (Exception ex)
            {
                return new PostStandardResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<PostStandardResponse> AddCommentAsync(AddCommentRequest request)
        {
            try
            {
                var (commentId, message) = await _postRepository.AddCommentAsync(request);
                var success = message?.Contains("successfully", StringComparison.OrdinalIgnoreCase) == true;
                return new PostStandardResponse { Success = success, Message = message ?? "Failed", Data = commentId };
            }
            catch (Exception ex)
            {
                return new PostStandardResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<List<CommentDto>> GetCommentsAsync(int postId, string postType = "POST")
        {
            try { return await _postRepository.GetCommentsAsync(postId, postType); }
            catch { return new List<CommentDto>(); }
        }

        public async Task<PostStandardResponse> AddAnswerAsync(AddAnswerRequest request)
        {
            try
            {
                var (answerId, message) = await _postRepository.AddAnswerAsync(request);
                var success = message?.Contains("successfully", StringComparison.OrdinalIgnoreCase) == true;
                return new PostStandardResponse { Success = success, Message = message ?? "Failed", Data = answerId };
            }
            catch (Exception ex)
            {
                return new PostStandardResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<List<AnswerDto>> GetAnswersAsync(int questionId)
        {
            try { return await _postRepository.GetAnswersAsync(questionId); }
            catch { return new List<AnswerDto>(); }
        }

        public async Task<PostStandardResponse> CreateAppreciationAsync(AppreciationCreateRequest request)
        {
            try
            {
                var (postId, message) = await _postRepository.CreateAppreciationAsync(request);
                var success = message?.Contains("successfully", StringComparison.OrdinalIgnoreCase) == true;
                return new PostStandardResponse { Success = success, Message = message ?? "Failed", Data = postId };
            }
            catch (Exception ex)
            {
                return new PostStandardResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }
    }
}
