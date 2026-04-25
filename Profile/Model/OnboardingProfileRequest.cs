using System.Text.Json.Serialization;

namespace PickleonProjectSolution.Profile.Model
{
    public class OnboardingProfileRequest
    {
        [JsonPropertyName("UserId")]
        public int UserId { get; set; }

        // ── Personal Info ────────────────────────────────────────────────────

        /// <summary>Maps payload key "fullName" → SP @FullName</summary>
        [JsonPropertyName("fullName")]
        public string? FullName { get; set; }

        /// <summary>Maps payload key "yearBorn" → SP @YearBorn (stored as string)</summary>
        [JsonPropertyName("yearBorn")]
        public string? Age { get; set; }

        [JsonPropertyName("gender")]
        public string? Gender { get; set; }

        [JsonPropertyName("location")]
        public string? Location { get; set; }

        // ── Playing Info ─────────────────────────────────────────────────────

        [JsonPropertyName("playingLevel")]
        public string? PlayingLevel { get; set; }

        /// <summary>Maps payload key "sinceMonth" → SP @PlayingSinceMonth</summary>
        [JsonPropertyName("sinceMonth")]
        public string? PlayingSinceMonth { get; set; }

        [JsonPropertyName("sinceYear")]
        public string? PlayingSinceYear { get; set; }

        [JsonPropertyName("powerHand")]
        public string? PowerHand { get; set; }

        [JsonPropertyName("backHand")]
        public string? BackHand { get; set; }

        [JsonPropertyName("duprLink")]
        public string? DuprLink { get; set; }

        /// <summary>Maps payload key "Often_seen_playing" → SP @PlayingImageUrl area / FavoriteCourts</summary>
        [JsonPropertyName("Often_seen_playing")]
        public string? OftenSeenPlaying { get; set; }

        // ── Images ───────────────────────────────────────────────────────────

        [JsonPropertyName("coverImageUrl")]
        public string? CoverImageUrl { get; set; }

        [JsonPropertyName("profileImageUrl")]
        public string? ProfileImageUrl { get; set; }

        [JsonPropertyName("PlayingImageUrl")]
        public string? PlayingImageUrl { get; set; }

        [JsonPropertyName("PlayingVideoUrl")]
        public string? PlayingVideoUrl { get; set; }

        [JsonPropertyName("NetPlayImageUrl")]
        public string? NetPlayImageUrl { get; set; }

        [JsonPropertyName("ExtraImageUrl")]
        public string? ExtraImageUrl { get; set; }

        // ── About & Skills ───────────────────────────────────────────────────

        [JsonPropertyName("about")]
        public string? About { get; set; }

        [JsonPropertyName("playingSkills")]
        public string? Skills { get; set; }

        [JsonPropertyName("equipment")]
        public string? Equipment { get; set; }

        // ── Club / Coaching ──────────────────────────────────────────────────

        [JsonPropertyName("coachName")]
        public string? CoachName { get; set; }

        [JsonPropertyName("trainingClub")]
        public string? TrainingLocation { get; set; }

        [JsonPropertyName("clubName")]
        public string? ClubName { get; set; }

        // ── Tournament Details ───────────────────────────────────────────────

        [JsonPropertyName("Tournament_name")]
        public string? TournamentName { get; set; }

        [JsonPropertyName("Category")]
        public string? Category { get; set; }

        [JsonPropertyName("Year")]
        public string? Year { get; set; }

        [JsonPropertyName("Result")]
        public string? Result { get; set; }
    }
}
