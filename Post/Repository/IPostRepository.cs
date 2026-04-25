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
        Task<List<PostDto>> GetPostsAsync(int? postId, int? userId);
    }
}
