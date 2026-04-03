using System.Text.Json.Serialization;

namespace PickleonProjectSolution.Profile.Model
{
    public class OnboardingProfileRequest
    {
        [JsonPropertyName("UserId")]
        public int UserId { get; set; }

        // Step 1
        [JsonPropertyName("FullName")]
        public string? FullName { get; set; }

        [JsonPropertyName("PlayingLevel")]
        public string? PlayingLevel { get; set; }

        [JsonPropertyName("PlayingSinceMonth")]
        public string? PlayingSinceMonth { get; set; }

        [JsonPropertyName("PlayingSinceYear")]
        public string? PlayingSinceYear { get; set; }

        [JsonPropertyName("PowerHand")]
        public string? PowerHand { get; set; }

        [JsonPropertyName("BackHand")]
        public string? BackHand { get; set; }

        // Step 2
        [JsonPropertyName("YearBorn")]
        public string? YearBorn { get; set; }

        [JsonPropertyName("Gender")]
        public string? Gender { get; set; }

        [JsonPropertyName("Location")]
        public string? Location { get; set; }

        [JsonPropertyName("DuprLink")]
        public string? DuprLink { get; set; }

        // Step 3
        [JsonPropertyName("CoverImageUrl")]
        public string? CoverImageUrl { get; set; }

        [JsonPropertyName("ProfileImageUrl")]
        public string? ProfileImageUrl { get; set; }

        [JsonPropertyName("PlayingImageUrl")]
        public string? PlayingImageUrl { get; set; }

        [JsonPropertyName("PlayingVideoUrl")]
        public string? PlayingVideoUrl { get; set; }

        [JsonPropertyName("NetPlayImageUrl")]
        public string? NetPlayImageUrl { get; set; }

        [JsonPropertyName("ExtraImageUrl")]
        public string? ExtraImageUrl { get; set; }

        // Step 4
        [JsonPropertyName("About")]
        public string? About { get; set; }

        [JsonPropertyName("Skills")]
        public string? Skills { get; set; }

        [JsonPropertyName("Equipment")]
        public string? Equipment { get; set; }

        // Step 5
        [JsonPropertyName("CoachName")]
        public string? CoachName { get; set; }

        [JsonPropertyName("TrainingLocation")]
        public string? TrainingLocation { get; set; }

        [JsonPropertyName("ClubName")]
        public string? ClubName { get; set; }

        // Tournament Details
        [JsonPropertyName("TournamentName")]
        public string? TournamentName { get; set; }

        [JsonPropertyName("Category")]
        public string? Category { get; set; }

        [JsonPropertyName("Year")]
        public string? Year { get; set; }

        [JsonPropertyName("Result")]
        public string? Result { get; set; }
    }
}
