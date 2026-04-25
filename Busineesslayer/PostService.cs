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

        public async Task<PostStandardResponse> CreateAppreciationAsync(AppreciationCreateRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.RecipientProfile) || string.IsNullOrEmpty(request.Message))
                {
                    return new PostStandardResponse { Success = false, Message = "Profile handle and message are both required" };
                }

                var (postId, message) = await _postRepository.CreateAppreciationAsync(request);

                if (postId.HasValue)
                {
                    return new PostStandardResponse { Success = true, Message = "Appreciation shared successfully", Data = new { PostId = postId } };
                }

                return new PostStandardResponse { Success = false, Message = message ?? "Failed to share appreciation" };
            }
            catch (Exception ex)
            {
                return new PostStandardResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }
    }
}
