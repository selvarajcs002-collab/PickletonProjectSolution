using PickleonProjectSolution.Post.Models;

namespace PickleonProjectSolution.Busineesslayer
{
    public interface IPostService
    {
        Task<PostStandardResponse> CreatePostAsync(StandardPostCreateRequest request);
        Task<PostStandardResponse> CreateQuestionAsync(QuestionCreateRequest request);
        Task<PostStandardResponse> CreateAppreciationAsync(AppreciationCreateRequest request);
    }
}
