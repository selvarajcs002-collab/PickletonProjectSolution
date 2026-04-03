using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PickleonProjectSolution.Post.Models;
using PickleonProjectSolution.Post.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace PickleonProjectSolution.Busineesslayer
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepository;

        public PostService(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }

        public async Task<ApiResponse<PostResponse>> CreatePostAsync(PostCreateRequest request)
        {
            try
            {
                var internalRequest = new PostRequest
                {
                    UserId = request.UserId,
                    Caption = request.Caption?.Trim(),
                    ImageUrl = request.ImageUrl?.Trim(),
                    Visibility = request.Visibility?.Trim() ?? "Public"
                };

                var (postId, message) = await _postRepository.ManagePostAsync(internalRequest, "INSERT");
                
                if (postId.HasValue)
                    return ApiResponse<PostResponse>.Success(message, new PostResponse { PostId = postId, Message = message });
                
                return ApiResponse<PostResponse>.Failure(message);
            }
            catch (Exception ex)
            {
                return ApiResponse<PostResponse>.Failure($"An error occurred: {ex.Message}");
            }
        }

        public async Task<ApiResponse<PostResponse>> UpdatePostAsync(PostUpdateRequest request)
        {
            try
            {
                var internalRequest = new PostRequest
                {
                    PostId = request.PostId,
                    UserId = request.UserId,
                    Caption = request.Caption?.Trim(),
                    ImageUrl = request.ImageUrl?.Trim(),
                    Visibility = request.Visibility?.Trim()
                };

                var (postId, message) = await _postRepository.ManagePostAsync(internalRequest, "UPDATE");

                if (postId.HasValue)
                    return ApiResponse<PostResponse>.Success(message, new PostResponse { PostId = postId, Message = message });

                return ApiResponse<PostResponse>.Failure(message);
            }
            catch (Exception ex)
            {
                return ApiResponse<PostResponse>.Failure($"An error occurred: {ex.Message}");
            }
        }

        public async Task<ApiResponse<PostResponse>> DeletePostAsync(int postId, int userId)
        {
            try
            {
                var internalRequest = new PostRequest { PostId = postId, UserId = userId };
                var (returnedId, message) = await _postRepository.ManagePostAsync(internalRequest, "DELETE");

                if (returnedId.HasValue)
                    return ApiResponse<PostResponse>.Success(message, new PostResponse { PostId = returnedId, Message = message });

                return ApiResponse<PostResponse>.Failure(message);
            }
            catch (Exception ex)
            {
                return ApiResponse<PostResponse>.Failure($"An error occurred: {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<PostDto>>> GetPostsAsync(int? postId, int? userId)
        {
            try
            {
                var posts = await _postRepository.GetPostsAsync(postId, userId);
                
                if (posts != null && posts.Count > 0)
                {
                    return ApiResponse<List<PostDto>>.Success("Posts fetched successfully", posts);
                }
                
                return ApiResponse<List<PostDto>>.Failure("No posts found", posts);
            }
            catch (Exception ex)
            {
                return ApiResponse<List<PostDto>>.Failure($"An error occurred: {ex.Message}");
            }
        }
    }
}
