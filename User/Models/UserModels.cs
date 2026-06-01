using System.ComponentModel.DataAnnotations;

namespace PickleonProjectSolution.User.Models
{
    // ── Search result item ────────────────────────────────────
    public class UserSearchResultDto
    {
        public int     UserId              { get; set; }
        public string  FullName            { get; set; } = string.Empty;
        public string? Avatar              { get; set; }
        public string? Location            { get; set; }
        public string? PlayingLevel        { get; set; }
        public int     FollowerCount       { get; set; }
        public int     ConnectionCount     { get; set; }
        public bool    IsFollowedByMe      { get; set; }
        public bool    IsConnectedByMe     { get; set; }
        public bool    IsConnectionAccepted{ get; set; }
    }

    // ── Full public profile ────────────────────────────────────
    public class PublicProfileDto
    {
        public int     UserId              { get; set; }
        public string  FullName            { get; set; } = string.Empty;
        public string? Avatar              { get; set; }
        public string? CoverImage          { get; set; }
        public string? Location            { get; set; }
        public string? PlayingLevel        { get; set; }
        public string? Gender              { get; set; }
        public string? Age                 { get; set; }
        public string? StartedPlayingMonth { get; set; }
        public string? StartedPlayingYear  { get; set; }
        public string? PowerHand           { get; set; }
        public string? BackhandType        { get; set; }
        public string? DuprLink            { get; set; }
        public string? FavoriteCourts      { get; set; }
        public int     FollowerCount       { get; set; }
        public int     FollowingCount      { get; set; }
        public int     ConnectionCount     { get; set; }
        public bool    IsFollowedByMe      { get; set; }
        public bool    IsConnectedByMe     { get; set; }
        public bool    IsConnectionAccepted{ get; set; }
    }

    // ── Request models ─────────────────────────────────────────
    public class ConnectionActionRequest
    {
        [Required] public int    RequesterId { get; set; }
        [Required] public int    ReceiverId  { get; set; }
        [Required] public string Mode        { get; set; } = string.Empty; // FOLLOW | UNFOLLOW | CONNECT
    }

    public class StandardResponse
    {
        public bool   Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data   { get; set; }
    }
}
