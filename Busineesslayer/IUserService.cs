using System.Threading.Tasks;
using PickleonProjectSolution.SignUp.Models.Request;
using PickleonProjectSolution.SignUp.Models.Response;
using PickleonProjectSolution.Profile.Model;
using PickleonProjectSolution.GetProfile;

namespace PickleonProjectSolution.Busineesslayer
{
    public interface IUserService
    {
        /// <summary>
        /// Connection string used by the service (read from configuration).
        /// </summary>
        string ConnectionString { get; }

        /// <summary>
        /// Creates a user from the sign-up request and returns the response.
        /// </summary>
        Task<SignUpResponse> CreateUserAsync(SignUpRequest request);

        /// <summary>
        /// Creates a full profile for an existing signup using sp_CreateFullProfile.
        /// </summary>
        Task<FullProfileResponse> CreateFullProfileAsync(FullProfileRequest request);

      /// <summary>
        /// New: Retrieves a full profile by Sign_up_id (long overload).
        /// </summary>
        Task<GetProfileResponse?> GetFullProfileBySignUpId(long signUpId);

        /// <summary>
        /// New: Saves the onboarding profile data using sp_save_user_profile.
        /// </summary>
        Task<ProfileSaveResponse> SaveUserProfileAsync(OnboardingProfileRequest request);
    }
}