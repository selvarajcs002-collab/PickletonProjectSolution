using System.Text.Json.Serialization;

namespace PickleonProjectSolution.SignUp.Models.Request
{
    public class SignUpRequest
    {
        [JsonPropertyName("Email_Id")]
        public string Email_Id { get; set; } = string.Empty;

        [JsonPropertyName("Password")]
        public string Password { get; set; } = string.Empty;
    }
}