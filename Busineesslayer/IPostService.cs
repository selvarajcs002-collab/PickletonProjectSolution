using PickleonProjectSolution.Post.Models;

namespace PickleonProjectSolution.Busineesslayer
{
    public interface IPostService
    {
        Task<PostStandardResponse> CreatePostAsync(StandardPostCreateRequest request);
        Task<PostStandardResponse> CreateQuestionAsync(QuestionCreateRequest request);
        Task<PostStandardResponse> CreateAppreciationAsync(AppreciationCreateRequest request);
        Task<PostStandardResponse> GetPostsAsync(int? postId = null, int? userId = null, int? requestingUserId = null);
        Task<PostStandardResponse> DeletePostAsync(int postId, int userId, string postType = "POST");
        Task<PostStandardResponse> UpdatePostAsync(UpdatePostRequest request);
        Task<LikeResponse>         ToggleLikeAsync(int postId, int userId, string postType = "POST");
        Task<PostStandardResponse> HidePostAsync(int postId, int userId, string postType = "POST");
        Task<PostStandardResponse> PinPostAsync(int postId, int userId, string postType = "POST");
        Task<PostStandardResponse> AddCommentAsync(AddCommentRequest request);
        Task<List<CommentDto>>     GetCommentsAsync(int postId, string postType = "POST");
        Task<PostStandardResponse> AddAnswerAsync(AddAnswerRequest request);
        Task<List<AnswerDto>>      GetAnswersAsync(int questionId);
    }
}
