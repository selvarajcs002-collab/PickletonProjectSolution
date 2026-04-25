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

        
    }
}