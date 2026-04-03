using System.Text.Json.Serialization;

namespace PickleonProjectSolution.Profile.Model;

public class LoginRequest
{
    [JsonPropertyName("email_Id")]
    public string Email_Id { get; set; }

    [JsonPropertyName("password")]
    public string Password { get; set; }
}
