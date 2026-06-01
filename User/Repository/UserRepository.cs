using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using PickleonProjectSolution.Constants;
using PickleonProjectSolution.User.Models;

namespace PickleonProjectSolution.User.Repository
{
    public interface IUserRepository
    {
        Task<List<UserSearchResultDto>> SearchUsersAsync(string query, int? requestingUserId);
        Task<PublicProfileDto?> GetPublicProfileAsync(int userId, int? requestingUserId);
        Task<string> ConnectionActionAsync(ConnectionActionRequest request);
        Task<List<UserSearchResultDto>> GetUserListAsync(int userId, int? requestingUserId, string mode);
    }

    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(Microsoft.Extensions.Configuration.IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection") ?? string.Empty;
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        public async Task<List<UserSearchResultDto>> SearchUsersAsync(string query, int? requestingUserId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Query",           query ?? string.Empty);
            parameters.Add("@RequestingUserId", requestingUserId);
            parameters.Add("@PageSize",        20);

            using var conn = CreateConnection();
            var result = await conn.QueryAsync<dynamic>(
                StoredProcedures.SearchUsers, parameters, commandType: CommandType.StoredProcedure);

            return result.Select(r => new UserSearchResultDto
            {
                UserId               = r.UserId,
                FullName             = r.FullName ?? "User",
                Avatar               = r.Avatar,
                Location             = r.Location,
                PlayingLevel         = r.PlayingLevel,
                FollowerCount        = r.FollowerCount    ?? 0,
                ConnectionCount      = r.ConnectionCount  ?? 0,
                IsFollowedByMe       = r.IsFollowedByMe   ?? false,
                IsConnectedByMe      = r.IsConnectedByMe  ?? false,
                IsConnectionAccepted = r.IsConnectionAccepted ?? false,
            }).ToList();
        }

        public async Task<PublicProfileDto?> GetPublicProfileAsync(int userId, int? requestingUserId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mode",       "GET_PROFILE");
            parameters.Add("@ReceiverId", userId);
            parameters.Add("@RequesterId", requestingUserId);
            parameters.Add("@OutMessage", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            using var conn = CreateConnection();
            var result = await conn.QueryFirstOrDefaultAsync<dynamic>(
                StoredProcedures.ManageUserConnections, parameters, commandType: CommandType.StoredProcedure);

            if (result == null) return null;

            return new PublicProfileDto
            {
                UserId               = result.UserId,
                FullName             = result.FullName             ?? "User",
                Avatar               = result.Avatar,
                CoverImage           = result.CoverImage,
                Location             = result.Location,
                PlayingLevel         = result.PlayingLevel,
                Gender               = result.Gender,
                Age                  = result.Age?.ToString(),
                StartedPlayingMonth  = result.StartedPlayingMonth,
                StartedPlayingYear   = result.StartedPlayingYear,
                PowerHand            = result.PowerHand,
                BackhandType         = result.BackhandType,
                DuprLink             = result.DuprLink,
                FavoriteCourts       = result.FavoriteCourts,
                FollowerCount        = result.FollowerCount        ?? 0,
                FollowingCount       = result.FollowingCount       ?? 0,
                ConnectionCount      = result.ConnectionCount      ?? 0,
                IsFollowedByMe       = result.IsFollowedByMe       ?? false,
                IsConnectedByMe      = result.IsConnectedByMe      ?? false,
                IsConnectionAccepted = result.IsConnectionAccepted ?? false,
            };
        }

        public async Task<string> ConnectionActionAsync(ConnectionActionRequest request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mode",       request.Mode);
            parameters.Add("@RequesterId", request.RequesterId);
            parameters.Add("@ReceiverId",  request.ReceiverId);
            parameters.Add("@OutMessage",  dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            using var conn = CreateConnection();
            await conn.ExecuteAsync(StoredProcedures.ManageUserConnections, parameters, commandType: CommandType.StoredProcedure);
            return parameters.Get<string>("@OutMessage") ?? "Done";
        }

        public async Task<List<UserSearchResultDto>> GetUserListAsync(int userId, int? requestingUserId, string mode)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mode",       mode);
            parameters.Add("@ReceiverId", userId);
            parameters.Add("@RequesterId", requestingUserId);
            parameters.Add("@OutMessage", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            using var conn = CreateConnection();
            var result = await conn.QueryAsync<dynamic>(
                StoredProcedures.ManageUserConnections, parameters, commandType: CommandType.StoredProcedure);

            return result.Select(r => new UserSearchResultDto
            {
                UserId               = r.UserId,
                FullName             = r.FullName ?? "User",
                Avatar               = r.Avatar,
                Location             = r.Location,
                PlayingLevel         = r.PlayingLevel,
                FollowerCount        = r.FollowerCount    ?? 0,
                ConnectionCount      = r.ConnectionCount  ?? 0,
                IsFollowedByMe       = r.IsFollowedByMe   ?? false,
                IsConnectedByMe      = r.IsConnectedByMe  ?? false,
                IsConnectionAccepted = r.IsConnectionAccepted ?? false,
            }).ToList();
        }
    }
}
