using System.Text.Json;
using System.Text.Json.Serialization;

namespace PickleonProjectSolution.Profile.Model
{
    public class FullProfileResponse
    {
        [JsonPropertyName("Sign_up_id")]
        public int Sign_up_id { get; set; }

        [JsonPropertyName("Message")]
        public string Message { get; set; } = "Profile created";

        public string ToJson(JsonSerializerOptions? options = null)
        {
            options ??= new JsonSerializerOptions { WriteIndented = true };
            return JsonSerializer.Serialize(this, options);
        }
    }
}
