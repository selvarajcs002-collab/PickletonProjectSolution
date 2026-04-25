using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Dapper;
using PickleonProjectSolution.Post.Models;
using System.Data;
using PickleonProjectSolution.Constants;
using PickleonProjectSolution.Utility;

namespace PickleonProjectSolution.Post.Repository
{
    public class PostRepository : IPostRepository
    {
        private readonly string _connectionString;

        public PostRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        }

        private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

        public async Task<(int? PostId, string Message)> CreatePostAsync(StandardPostCreateRequest request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mode", "INSERT");
            parameters.Add("@UserId", request.UserId);
            parameters.Add("@Caption", request.Caption);
            parameters.Add("@ImageUrl", request.MediaUrl);
            parameters.Add("@Visibility", request.Visibility);
            parameters.Add("@OutPostId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            using (var conn = CreateConnection())
            {
                await conn.ExecuteAsync(StoredProcedures.ManagePosts, parameters, commandType: CommandType.StoredProcedure);
                return (parameters.Get<int?>("@OutPostId"), parameters.Get<string>("@Message"));
            }
        }

        public async Task<(int? PostId, string Message)> CreateQuestionAsync(QuestionCreateRequest request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mode", "QUESTION");
            parameters.Add("@UserId", request.UserId);
            parameters.Add("@Caption", request.Question);
            parameters.Add("@Visibility", request.Visibility);
            parameters.Add("@OutPostId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            using (var conn = CreateConnection())
            {
                await conn.ExecuteAsync(StoredProcedures.ManagePosts, parameters, commandType: CommandType.StoredProcedure);
                return (parameters.Get<int?>("@OutPostId"), parameters.Get<string>("@Message"));
            }
        }

        public async Task<(int? PostId, string Message)> CreateAppreciationAsync(AppreciationCreateRequest request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mode", "APPRECIATION");
            parameters.Add("@UserId", request.UserId);
            parameters.Add("@Caption", request.Message);
            parameters.Add("@ImageUrl", request.RecipientProfile); // Using ImageUrl for profile handle for now
            parameters.Add("@Visibility", request.Visibility);
            parameters.Add("@OutPostId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            using (var conn = CreateConnection())
            {
                await conn.ExecuteAsync(StoredProcedures.ManagePosts, parameters, commandType: CommandType.StoredProcedure);
                return (parameters.Get<int?>("@OutPostId"), parameters.Get<string>("@Message"));
            }
        }

        public async Task<List<PostDto>> GetPostsAsync(int? postId, int? userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mode", "GET");
            parameters.Add("@PostId", postId);
            parameters.Add("@UserId", userId);
            parameters.Add("@OutPostId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            using (var conn = CreateConnection())
            {
                var result = await conn.QueryAsync<dynamic>(StoredProcedures.ManagePosts, parameters, commandType: CommandType.StoredProcedure);
                
                var posts = new List<PostDto>();
                foreach (var item in result)
                {
                    posts.Add(new PostDto
                    {
                        PostId = item.PostId?.ToString(),
                        Content = item.Caption,
                        ImageUrl = item.ImageUrl,
                        Visibility = item.Visibility,
                        Time = item.CreatedAt != null ? TimeHelper.GetTimeAgo((DateTime)item.CreatedAt) : null,
                        User = new UserDto
                        {
                            UserId = item.UserId,
                            Name = item.Name ?? "Unknown",
                            Avatar = item.Avatar,
                            IsPro = item.IsPro ?? false,
                            Location = item.Location
                        },
                        Likes = item.Likes ?? 0,
                        Comments = item.Comments ?? 0,
                        Shares = item.Shares ?? 0
                    });
                }
                return posts;
            }
        }
    }
}
