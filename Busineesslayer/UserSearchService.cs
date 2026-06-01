using System.Collections.Generic;
using System.Threading.Tasks;
using PickleonProjectSolution.User.Models;
using PickleonProjectSolution.User.Repository;

namespace PickleonProjectSolution.Busineesslayer
{
    public interface IUserSearchService
    {
        Task<List<UserSearchResultDto>> SearchUsersAsync(string query, int? requestingUserId);
        Task<PublicProfileDto?>         GetPublicProfileAsync(int userId, int? requestingUserId);
        Task<StandardResponse>          ConnectionActionAsync(ConnectionActionRequest request);
        Task<List<UserSearchResultDto>> GetUserListAsync(int userId, int? requestingUserId, string mode);
    }

    public class UserSearchService : IUserSearchService
    {
        private readonly IUserRepository _repo;
        private readonly INotificationService _notificationService;

        public UserSearchService(IUserRepository repo, INotificationService notificationService)
        {
            _repo = repo;
            _notificationService = notificationService;
        }

        public async Task<List<UserSearchResultDto>> SearchUsersAsync(string query, int? requestingUserId)
        {
            try   { return await _repo.SearchUsersAsync(query, requestingUserId); }
            catch { return new List<UserSearchResultDto>(); }
        }

        public async Task<PublicProfileDto?> GetPublicProfileAsync(int userId, int? requestingUserId)
        {
            try   { return await _repo.GetPublicProfileAsync(userId, requestingUserId); }
            catch { return null; }
        }

        public async Task<StandardResponse> ConnectionActionAsync(ConnectionActionRequest request)
        {
            try
            {
                var message = await _repo.ConnectionActionAsync(request);
                var success = !message.Contains("Error", System.StringComparison.OrdinalIgnoreCase);

                // ── Inject notifications on successful actions ──
                if (success)
                {
                    try
                    {
                        if (request.Mode == "FOLLOW")
                        {
                            await _notificationService.CreateNotificationAsync(new CreateNotificationRequest
                            {
                                UserId      = request.ReceiverId,
                                ActorUserId = request.RequesterId,
                                Type        = "FOLLOW",
                                Message     = "started following you.",
                                ReferenceId = null
                            });
                        }
                        else if (request.Mode == "CONNECT" && message.Contains("sent", System.StringComparison.OrdinalIgnoreCase))
                        {
                            await _notificationService.CreateNotificationAsync(new CreateNotificationRequest
                            {
                                UserId      = request.ReceiverId,
                                ActorUserId = request.RequesterId,
                                Type        = "CONNECT_REQUEST",
                                Message     = "sent you a connection request.",
                                ReferenceId = null
                            });
                        }
                        else if (request.Mode == "ACCEPT_CONNECTION")
                        {
                            await _notificationService.CreateNotificationAsync(new CreateNotificationRequest
                            {
                                UserId      = request.ReceiverId,
                                ActorUserId = request.RequesterId,
                                Type        = "CONNECT_ACCEPTED",
                                Message     = "accepted your connection request.",
                                ReferenceId = null
                            });
                        }
                    }
                    catch { /* notification failure should not block the action */ }
                }

                return new StandardResponse { Success = success, Message = message };
            }
            catch (System.Exception ex)
            {
                return new StandardResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<List<UserSearchResultDto>> GetUserListAsync(int userId, int? requestingUserId, string mode)
        {
            try   { return await _repo.GetUserListAsync(userId, requestingUserId, mode); }
            catch { return new List<UserSearchResultDto>(); }
        }
    }
}
