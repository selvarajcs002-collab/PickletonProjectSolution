using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PickleonProjectSolution.Profile.Model
{
    public class FullProfileRequest
    {
        [JsonPropertyName("Sign_up_id")]
        public int Sign_up_id { get; set; }

        [JsonPropertyName("userName")]
        public string? UserName { get; set; }

        [JsonPropertyName("Age")]
        public int? Age { get; set; }

        [JsonPropertyName("Gender")]
        public string? Gender { get; set; }

        [JsonPropertyName("Playing_level")]
        public string? Playing_level { get; set; }

        [JsonPropertyName("Location")]
        public string? Location { get; set; }

        [JsonPropertyName("Playing_since")]
        public string? Playing_since { get; set; }

        [JsonPropertyName("Power_hand")]
        public string? Power_hand { get; set; }

        [JsonPropertyName("Back_hand")]
        public string? Back_hand { get; set; }

        [JsonPropertyName("DUPR_profile_link")]
        public string? DUPR_profile_link { get; set; }

        [JsonPropertyName("Often_seen_playing")]
        public string? Often_seen_playing { get; set; }

        [JsonPropertyName("About")]
        public string? About { get; set; }

        [JsonPropertyName("Skills")]
        public string? Skills { get; set; }

        [JsonPropertyName("Coach_name")]
        public string? Coach_name { get; set; }

        [JsonPropertyName("Club")]
        public string? Club { get; set; }

        [JsonPropertyName("Training_location")]
        public string? Training_location { get; set; }

        [JsonPropertyName("Equipment")]
        public string? Equipment { get; set; }

        [JsonPropertyName("Tournament_name")]
        public string? Tournament_name { get; set; }

        [JsonPropertyName("Category")]
        public string? Category { get; set; }

        [JsonPropertyName("Year")]
        public int? Year { get; set; }

        [JsonPropertyName("Result")]
        public string? Result { get; set; }

        public static async Task<FullProfileRequest> FromJsonFileAsync(string path, JsonSerializerOptions? options = null)
        {
            if (path is null) throw new ArgumentNullException(nameof(path));
            options ??= new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            await using var stream = File.OpenRead(path);
            var dto = await JsonSerializer.DeserializeAsync<FullProfileRequest>(stream, options).ConfigureAwait(false);
            return dto ?? new FullProfileRequest();
        }

        public static FullProfileRequest FromJsonFile(string path, JsonSerializerOptions? options = null)
        {
            if (path is null) throw new ArgumentNullException(nameof(path));
            options ??= new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<FullProfileRequest>(json, options) ?? new FullProfileRequest();
        }
    }
}