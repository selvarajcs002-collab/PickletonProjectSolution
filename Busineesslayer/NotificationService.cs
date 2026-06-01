using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using PickleonProjectSolution.Constants;
using PickleonProjectSolution.Hubs;
using PickleonProjectSolution.User.Models;
using System.Data;

namespace PickleonProjectSolution.Busineesslayer
{
    public class NotificationService : INotificationService
    {
        private readonly string _connectionString;
        private readonly ILogger<NotificationService> _logger;
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationService(IConfiguration configuration, ILogger<NotificationService> logger, IHubContext<NotificationHub> hubContext)
        {
            _logger = logger;
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
            _hubContext = hubContext;
        }

        public async Task<List<NotificationDto>> GetNotificationsAsync(int userId)
        {
            var list = new List<NotificationDto>();
            try
            {
                await using var conn = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand(StoredProcedures.ManageNotifications, conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add(new SqlParameter("@Mode", SqlDbType.NVarChar, 20) { Value = "GET" });
                cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int) { Value = userId });

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new NotificationDto
                    {
                        NotificationId = Convert.ToInt32(reader["NotificationId"]),
                        UserId = Convert.ToInt32(reader["UserId"]),
                        ActorUserId = Convert.ToInt32(reader["ActorUserId"]),
                        Type = reader["Type"]?.ToString() ?? "",
                        Message = reader["Message"]?.ToString(),
                        ReferenceId = reader["ReferenceId"] != DBNull.Value ? Convert.ToInt32(reader["ReferenceId"]) : null,
                        IsRead = Convert.ToBoolean(reader["IsRead"]),
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                        ActorName = reader["ActorName"]?.ToString() ?? "Unknown",
                        ActorAvatar = reader["ActorAvatar"] != DBNull.Value ? reader["ActorAvatar"]?.ToString() : null
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching notifications for UserId={UserId}", userId);
            }
            return list;
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            try
            {
                await using var conn = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand(StoredProcedures.ManageNotifications, conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add(new SqlParameter("@Mode", SqlDbType.NVarChar, 20) { Value = "COUNT" });
                cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int) { Value = userId });

                await conn.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unread count for UserId={UserId}", userId);
                return 0;
            }
        }

        public async Task MarkAllReadAsync(int userId)
        {
            try
            {
                await using var conn = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand(StoredProcedures.ManageNotifications, conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add(new SqlParameter("@Mode", SqlDbType.NVarChar, 20) { Value = "MARK_READ" });
                cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int) { Value = userId });

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking notifications read for UserId={UserId}", userId);
            }
        }

        public async Task CreateNotificationAsync(CreateNotificationRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand(StoredProcedures.ManageNotifications, conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add(new SqlParameter("@Mode", SqlDbType.NVarChar, 20) { Value = "INSERT" });
                cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int) { Value = request.UserId });
                cmd.Parameters.Add(new SqlParameter("@ActorUserId", SqlDbType.Int) { Value = request.ActorUserId });
                cmd.Parameters.Add(new SqlParameter("@Type", SqlDbType.NVarChar, 50) { Value = request.Type });
                cmd.Parameters.Add(new SqlParameter("@Message", SqlDbType.NVarChar, 500)
                {
                    Value = (object?)request.Message ?? DBNull.Value
                });
                cmd.Parameters.Add(new SqlParameter("@ReferenceId", SqlDbType.Int)
                {
                    Value = (object?)request.ReferenceId ?? DBNull.Value
                });

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                // ── Broadcast via SignalR to the recipient ──
                // Use a generic object that matches what the frontend expects
                var liveNotification = new 
                {
                    UserId = request.UserId,
                    ActorUserId = request.ActorUserId,
                    Type = request.Type,
                    Message = request.Message,
                    ReferenceId = request.ReferenceId,
                    CreatedAt = DateTime.UtcNow
                };

                await _hubContext.Clients.Group(request.UserId.ToString()).SendAsync("ReceiveNotification", liveNotification);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating notification for UserId={UserId}", request.UserId);
            }
        }
    }
}
