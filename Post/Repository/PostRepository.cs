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



        public async Task<(int? PostId, string Message)> DeletePostAsync(int postId, int userId, string postType = "POST")
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mode", "DELETE");
            parameters.Add("@PostId", postId);
            parameters.Add("@UserId", userId);
            parameters.Add("@RequestingUserId", userId);
            parameters.Add("@PostType", postType);
            parameters.Add("@OutPostId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            using (var conn = CreateConnection())
            {
                await conn.ExecuteAsync(StoredProcedures.ManagePosts, parameters, commandType: CommandType.StoredProcedure);
                return (parameters.Get<int?>("@OutPostId"), parameters.Get<string>("@Message"));
            }
        }

        public async Task<(int? PostId, string Message)> UpdatePostAsync(UpdatePostRequest request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mode", "UPDATE");
            parameters.Add("@PostId", request.PostId);
            parameters.Add("@UserId", request.UserId);
            parameters.Add("@Caption", request.Caption);
            parameters.Add("@ImageUrl", request.ImageUrl);
            parameters.Add("@Visibility", request.Visibility);
            parameters.Add("@RequestingUserId", request.UserId); // Send the owner's ID
            parameters.Add("@PostType", request.PostType);
            parameters.Add("@OutPostId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            using (var conn = CreateConnection())
            {
                await conn.ExecuteAsync(StoredProcedures.ManagePosts, parameters, commandType: CommandType.StoredProcedure);
                return (parameters.Get<int?>("@OutPostId"), parameters.Get<string>("@Message"));
            }
        }

        public async Task<List<PostDto>> GetPostsAsync(int? postId, int? userId, int? requestingUserId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mode", "GET");
            parameters.Add("@PostId", postId);
            parameters.Add("@UserId", userId);
            parameters.Add("@Caption", null);
            parameters.Add("@ImageUrl", null);
            parameters.Add("@Visibility", null);
            parameters.Add("@RequestingUserId", requestingUserId);
            parameters.Add("@PostType", null);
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
                        Shares = item.Shares ?? 0,
                        IsLikedByMe  = item.IsLikedByMe  ?? false,
                        IsPinnedByMe = item.IsPinnedByMe ?? false,
                        PostType     = ((string)(item.PostType ?? "POST")).ToLower(),
                        RecipientName = item.RecipientName,
                        RecipientId   = item.RecipientId
                    });
                }
                return posts;
            }
        }

        public async Task<(bool IsLiked, int LikeCount, string Message)> ToggleLikeAsync(int postId, int userId, string postType = "POST")
        {
            var parameters = new DynamicParameters();
            parameters.Add("@PostId", postId);
            parameters.Add("@UserId", userId);
            parameters.Add("@PostType", postType);
            parameters.Add("@IsLiked",   dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@LikeCount", dbType: DbType.Int32,   direction: ParameterDirection.Output);
            parameters.Add("@Message",   dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            using (var conn = CreateConnection())
            {
                await conn.ExecuteAsync(StoredProcedures.ManagePostLikes, parameters, commandType: CommandType.StoredProcedure);
                return (
                    parameters.Get<bool>("@IsLiked"),
                    parameters.Get<int>("@LikeCount"),
                    parameters.Get<string>("@Message")
                );
            }
        }

        public async Task<string> HidePostAsync(int postId, int userId, string postType = "POST")
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mode",   "HIDE");
            parameters.Add("@PostId", postId);
            parameters.Add("@UserId", userId);
            parameters.Add("@PostType", postType);
            parameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            using (var conn = CreateConnection())
            {
                await conn.ExecuteAsync(StoredProcedures.ManageHiddenPosts, parameters, commandType: CommandType.StoredProcedure);
                return parameters.Get<string>("@Message");
            }
        }

        public async Task<string> PinPostAsync(int postId, int userId, string postType = "POST")
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mode",   "PIN");
            parameters.Add("@PostId", postId);
            parameters.Add("@UserId", userId);
            parameters.Add("@PostType", postType);
            parameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            using (var conn = CreateConnection())
            {
                await conn.ExecuteAsync(StoredProcedures.ManagePinnedPosts, parameters, commandType: CommandType.StoredProcedure);
                return parameters.Get<string>("@Message");
            }
        }

        public async Task<(int? CommentId, string Message)> AddCommentAsync(AddCommentRequest request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mode",        "INSERT");
            parameters.Add("@PostId",      request.PostId);
            parameters.Add("@UserId",      request.UserId);
            parameters.Add("@CommentText", request.CommentText);
            parameters.Add("@PostType",    request.PostType);
            parameters.Add("@OutCommentId", dbType: DbType.Int32,  direction: ParameterDirection.Output);
            parameters.Add("@Message",      dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            using (var conn = CreateConnection())
            {
                await conn.ExecuteAsync(StoredProcedures.ManagePostComments, parameters, commandType: CommandType.StoredProcedure);
                return (parameters.Get<int?>("@OutCommentId"), parameters.Get<string>("@Message"));
            }
        }

        public async Task<List<CommentDto>> GetCommentsAsync(int postId, string postType = "POST")
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mode",         "GET");
            parameters.Add("@PostId",       postId);
            parameters.Add("@PostType",     postType);
            parameters.Add("@OutCommentId", dbType: DbType.Int32,  direction: ParameterDirection.Output);
            parameters.Add("@Message",      dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            using (var conn = CreateConnection())
            {
                var result = await conn.QueryAsync<dynamic>(StoredProcedures.ManagePostComments, parameters, commandType: CommandType.StoredProcedure);
                return result.Select(r => new CommentDto
                {
                    CommentId   = r.CommentId,
                    PostId      = r.PostId,
                    UserId      = r.UserId,
                    CommentText = r.CommentText ?? string.Empty,
                    Time        = r.CreatedAt != null ? TimeHelper.GetTimeAgo((DateTime)r.CreatedAt) : string.Empty,
                    UserName    = r.UserName   ?? "User",
                    UserAvatar  = r.UserAvatar
                }).ToList();
            }
        }

        public async Task<(int? AnswerId, string Message)> AddAnswerAsync(AddAnswerRequest request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mode",       "INSERT");
            parameters.Add("@QuestionId", request.QuestionId);
            parameters.Add("@UserId",     request.UserId);
            parameters.Add("@AnswerText", request.AnswerText);
            parameters.Add("@OutAnswerId", dbType: DbType.Int32,  direction: ParameterDirection.Output);
            parameters.Add("@Message",     dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            using (var conn = CreateConnection())
            {
                await conn.ExecuteAsync(StoredProcedures.ManageQuestionAnswers, parameters, commandType: CommandType.StoredProcedure);
                return (parameters.Get<int?>("@OutAnswerId"), parameters.Get<string>("@Message"));
            }
        }

        public async Task<List<AnswerDto>> GetAnswersAsync(int questionId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mode",       "GET");
            parameters.Add("@QuestionId", questionId);
            parameters.Add("@OutAnswerId", dbType: DbType.Int32,  direction: ParameterDirection.Output);
            parameters.Add("@Message",     dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            using (var conn = CreateConnection())
            {
                var result = await conn.QueryAsync<dynamic>(StoredProcedures.ManageQuestionAnswers, parameters, commandType: CommandType.StoredProcedure);
                return result.Select(r => new AnswerDto
                {
                    AnswerId   = r.AnswerId,
                    QuestionId = r.QuestionId,
                    UserId     = r.UserId,
                    AnswerText = r.AnswerText ?? string.Empty,
                    Time       = r.CreatedAt != null ? TimeHelper.GetTimeAgo((DateTime)r.CreatedAt) : string.Empty,
                    UserName   = r.UserName  ?? "User",
                    UserAvatar = r.UserAvatar
                }).ToList();
            }
        }

        public async Task<(int? PostId, string Message)> CreateAppreciationAsync(AppreciationCreateRequest request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@FromUserId", request.UserId);
            parameters.Add("@ToUserId",   request.ToUserId);
            parameters.Add("@Message",    request.Message);
            parameters.Add("@Visibility", request.Visibility);
            parameters.Add("@AppreciationId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@OutMessage",     dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            using (var conn = CreateConnection())
            {
                await conn.ExecuteAsync(StoredProcedures.CreateAppreciation, parameters, commandType: CommandType.StoredProcedure);
                return (parameters.Get<int?>("@AppreciationId"), parameters.Get<string>("@OutMessage"));
            }
        }
    }
}
