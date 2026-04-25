using PickleonProjectSolution.GetProfile;
using PickleonProjectSolution.Profile.Model;

namespace PickleonProjectSolution.Busineesslayer
{
    public interface IProfileService
    {
        /// <summary>
        /// Connection string used by the service (read from configuration).
        /// </summary>
        string ConnectionString { get; }

        /// <summary>
        /// Creates a full profile for an existing signup using sp_CreateFullProfile.
        /// </summary>
        Task<FullProfileResponse> CreateFullProfileAsync(FullProfileRequest request);

        /// <summary>
        /// Retrieves the full profile of a user by their UserId (from UserProfiles table).
        /// Uses sp_GetProfileByUserId.
        /// </summary>
        Task<GetProfileResponse?> GetFullProfileByUserId(int userId);

        /// <summary>
        /// Saves the onboarding profile data using sp_save_user_profile.
        /// </summary>
        Task<ProfileSaveResponse> SaveUserProfileAsync(OnboardingProfileRequest request);
    }
}
