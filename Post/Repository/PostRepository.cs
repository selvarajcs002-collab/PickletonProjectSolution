using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PickleonProjectSolution.Post.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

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

        public async Task<(int? PostId, string Message)> ManagePostAsync(PostRequest request, string mode)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("sp_manage_posts", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Mode", mode);
                    cmd.Parameters.AddWithValue("@PostId", (object?)request.PostId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@UserId", (object?)request.UserId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Caption", (object?)request.Caption ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ImageUrl", (object?)request.ImageUrl ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Visibility", (object?)request.Visibility ?? "Public");

                    var outPostIdParam = new SqlParameter("@OutPostId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    var messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 500) { Direction = ParameterDirection.Output };

                    cmd.Parameters.Add(outPostIdParam);
                    cmd.Parameters.Add(messageParam);

                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();

                    int? postId = outPostIdParam.Value != DBNull.Value ? (int?)outPostIdParam.Value : null;
                    string message = messageParam.Value?.ToString() ?? string.Empty;

                    return (postId, message);
                }
            }
        }

        public async Task<List<PostDto>> GetPostsAsync(int? postId, int? userId)
        {
            var posts = new List<PostDto>();

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("sp_manage_posts", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Mode", "GET");
                    cmd.Parameters.AddWithValue("@PostId", (object?)postId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@UserId", (object?)userId ?? DBNull.Value);
                    
                    cmd.Parameters.Add(new SqlParameter("@OutPostId", SqlDbType.Int) { Direction = ParameterDirection.Output });
                    cmd.Parameters.Add(new SqlParameter("@Message", SqlDbType.NVarChar, 500) { Direction = ParameterDirection.Output });

                    await conn.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var post = new PostDto
                            {
                                PostId = reader["PostId"]?.ToString(),
                                Content = reader["Caption"] != DBNull.Value ? reader["Caption"].ToString() : null,
                                ImageUrl = reader["ImageUrl"] != DBNull.Value ? reader["ImageUrl"].ToString() : null,
                                Visibility = reader["Visibility"] != DBNull.Value ? reader["Visibility"].ToString() : null,
                                Time = reader["CreatedAt"] != DBNull.Value ? TimeHelper.GetTimeAgo(Convert.ToDateTime(reader["CreatedAt"])) : null,
                                User = new UserDto
                                {
                                    UserId = Convert.ToInt32(reader["UserId"]),
                                    Name = HasColumn(reader, "Name") && reader["Name"] != DBNull.Value ? reader["Name"].ToString() : "Unknown",
                                    Avatar = HasColumn(reader, "Avatar") && reader["Avatar"] != DBNull.Value ? reader["Avatar"].ToString() : null,
                                    IsPro = HasColumn(reader, "IsPro") && reader["IsPro"] != DBNull.Value && Convert.ToBoolean(reader["IsPro"]),
                                    Location = HasColumn(reader, "Location") && reader["Location"] != DBNull.Value ? reader["Location"].ToString() : null
                                }
                            };
                            
                            // Mocking likes/comments/shares for now if not in DB
                            post.Likes = HasColumn(reader, "Likes") && reader["Likes"] != DBNull.Value ? Convert.ToInt32(reader["Likes"]) : 0;
                            post.Comments = HasColumn(reader, "Comments") && reader["Comments"] != DBNull.Value ? Convert.ToInt32(reader["Comments"]) : 0;
                            post.Shares = HasColumn(reader, "Shares") && reader["Shares"] != DBNull.Value ? Convert.ToInt32(reader["Shares"]) : 0;

                            posts.Add(post);
                        }
                    }
                }
            }

            return posts;
        }

        private bool HasColumn(IDataRecord dr, string columnName)
        {
            for (int i = 0; i < dr.FieldCount; i++)
            {
                if (dr.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }
}
