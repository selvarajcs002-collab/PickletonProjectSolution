using System.Text.Json.Serialization;

namespace PickleonProjectSolution.SignUp.Models.Response
{
    public class SignUpResponse
    {
        [JsonPropertyName("User_Id")]
        public string User_Id { get; set; } = string.Empty;

        [JsonPropertyName("Email_Id")]
        public string Email_Id { get; set; } = string.Empty;

        [JsonPropertyName("Message")]
        public string Message { get; set; } = "User created";
    }
}