using PickleonProjectSolution.Post.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PickleonProjectSolution.Post.Repository
{
    public interface IPostRepository
    {
        Task<(int? PostId, string Message)> CreatePostAsync(StandardPostCreateRequest request);
        Task<(int? PostId, string Message)> CreateQuestionAsync(QuestionCreateRequest request);
        Task<(int? PostId, string Message)> CreateAppreciationAsync(AppreciationCreateRequest request);
        Task<(int? PostId, string Message)> DeletePostAsync(int postId, int userId, string postType = "POST");
        Task<(int? PostId, string Message)> UpdatePostAsync(UpdatePostRequest request);
        Task<List<PostDto>> GetPostsAsync(int? postId, int? userId, int? requestingUserId);
        Task<(bool IsLiked, int LikeCount, string Message)> ToggleLikeAsync(int postId, int userId, string postType = "POST");
        Task<string> HidePostAsync(int postId, int userId, string postType = "POST");
        Task<string> PinPostAsync(int postId, int userId, string postType = "POST");
        Task<(int? CommentId, string Message)> AddCommentAsync(AddCommentRequest request);
        Task<List<CommentDto>> GetCommentsAsync(int postId, string postType = "POST");
        Task<(int? AnswerId, string Message)> AddAnswerAsync(AddAnswerRequest request);
        Task<List<AnswerDto>> GetAnswersAsync(int questionId);
    }
}
