using System.Text.Json.Serialization;

namespace PickleonProjectSolution.Profile.Model
{
    // ── Tournament entry (matches UI TournamentEntry type) ───────────────────────
    public class TournamentItem
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("category")]
        public string? Category { get; set; }

        [JsonPropertyName("year")]
        public string? Year { get; set; }

        [JsonPropertyName("result")]
        public string? Result { get; set; }
    }

    public class OnboardingProfileRequest
    {
        [JsonPropertyName("userId")]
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

        // ── New Coach Record Fields ──────────────────────────────────────────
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

        // ── Tournaments (JSON string from UI) ─────────────────────────────────
        // UI sends: Tournaments: JSON.stringify([{name, category, year, result}, ...])
        // This arrives as a plain JSON string value — NOT an inline array.
        // The service passes it directly to @TournamentsJson in the SP.
        [JsonPropertyName("Tournaments")]
        public string? Tournaments { get; set; }
    }
}
