using System.Text.Json.Serialization;

namespace PickleonProjectSolution.Profile.Model
{
    public class ProfileSaveResponse
    {
        [JsonPropertyName("status")]
        public int Status { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }
    }
}
