using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PickleonProjectSolution.GetProfile
{
    public class GetProfileResponse
    {
        [JsonPropertyName("SignUpId")]
        public int SignUpId { get; set; }

        [JsonPropertyName("email_ID")]
        public string? Email_ID { get; set; }

        // UserProfile
        [JsonPropertyName("User_id")]
        public int? User_id { get; set; }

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

        [JsonPropertyName("ProfileCreatedAt")]
        public DateTime? ProfileCreatedAt { get; set; }

        // PlayingHistory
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

        // ── New Coach Fields ──
        [JsonPropertyName("coachingSince")]
        public string? CoachingSince { get; set; }

        [JsonPropertyName("openTo")]
        public string? OpenTo { get; set; }

        [JsonPropertyName("coachingTrainingLevel")]
        public string? CoachingTrainingLevel { get; set; }

        [JsonPropertyName("coachingLocation")]
        public string? CoachingLocation { get; set; }

        [JsonPropertyName("coachingSpecialisation")]
        public string? CoachingSpecialisation { get; set; }

        [JsonPropertyName("certification")]
        public string? Certification { get; set; }

        [JsonPropertyName("PlayingHistoryCreatedAt")]
        public DateTime? PlayingHistoryCreatedAt { get; set; }

        // NotableTournaments — returned as a JSON string from SP (FOR JSON PATH)
        // UI reads: JSON.parse(profile.Tournaments) → array of {name, category, year, result}
        [JsonPropertyName("Tournaments")]
        public string? Tournaments { get; set; }

        [JsonPropertyName("ProfileImageURL")]
        public string? ProfileImageUrl { get; set; }

        [JsonPropertyName("BackgroundImageURL")]
        public string? BackgroundImageUrl { get; set; }

        [JsonPropertyName("AdditionalImageURL")]
        public List<string> AdditionalImageUrls { get; set; } = new();

        public string ToJson(JsonSerializerOptions? options = null)
        {
            options ??= new JsonSerializerOptions { WriteIndented = true, PropertyNameCaseInsensitive = true };
            return JsonSerializer.Serialize(this, options);
        }

        public static async Task<GetProfileResponse> FromJsonFileAsync(string path, JsonSerializerOptions? options = null)
        {
            if (path is null) throw new ArgumentNullException(nameof(path));
            options ??= new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            await using var stream = File.OpenRead(path);
            var dto = await JsonSerializer.DeserializeAsync<GetProfileResponse>(stream, options).ConfigureAwait(false);
            return dto ?? new GetProfileResponse();
        }

        public static GetProfileResponse FromJsonFile(string path, JsonSerializerOptions? options = null)
        {
            if (path is null) throw new ArgumentNullException(nameof(path));
            options ??= new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<GetProfileResponse>(json, options) ?? new GetProfileResponse();
        }
    }
}