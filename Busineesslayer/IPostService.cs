using System.Collections.Generic;
using System.Threading.Tasks;
using PickleonProjectSolution.Post.Models;

namespace PickleonProjectSolution.Busineesslayer
{
    public interface IPostService
    {
        Task<ApiResponse<PostResponse>> CreatePostAsync(PostCreateRequest request);
        Task<ApiResponse<PostResponse>> UpdatePostAsync(PostUpdateRequest request);
        Task<ApiResponse<PostResponse>> DeletePostAsync(int postId, int userId);
        Task<ApiResponse<List<PostDto>>> GetPostsAsync(int? postId, int? userId);
    }
}
