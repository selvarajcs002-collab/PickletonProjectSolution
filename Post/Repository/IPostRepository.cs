using System.Collections.Generic;
using System.Threading.Tasks;
using PickleonProjectSolution.Post.Models;

namespace PickleonProjectSolution.Post.Repository
{
    public interface IPostRepository
    {
        Task<(int? PostId, string Message)> ManagePostAsync(PostRequest request, string mode);
        Task<List<PostDto>> GetPostsAsync(int? postId, int? userId);
    }
}
