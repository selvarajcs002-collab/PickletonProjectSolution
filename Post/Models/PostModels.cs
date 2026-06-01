using System.ComponentModel.DataAnnotations;

namespace PickleonProjectSolution.Post.Models
{
    public class PostStandardResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }
    }

    public class StandardPostCreateRequest
    {
        [Required]
        public int UserId { get; set; }

        public string? Caption { get; set; }

        [Required(ErrorMessage = "Image or Video is required for a standard post")]
        public string MediaUrl { get; set; } = string.Empty;

        public string Visibility { get; set; } = "Public";
    }

    public class QuestionCreateRequest
    {
        [Required]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Question text is required")]
        public string Question { get; set; } = string.Empty;

        public string Visibility { get; set; } = "Public";
    }

    public class AppreciationCreateRequest
    {
        [Required] public int UserId { get; set; }
        [Required] public int ToUserId { get; set; }
        [Required] public string Message { get; set; } = string.Empty;
        public string Visibility { get; set; } = "Public";
    }

    // ── Post interaction requests ──────────────────────────────
    public class PostInteractionRequest
    {
        [Required] public int PostId  { get; set; }
        [Required] public int UserId  { get; set; }
        public string PostType { get; set; } = "POST";  // "POST" or "QUESTION"
    }

    public class UpdatePostRequest
    {
        [Required] public int    PostId     { get; set; }
        [Required] public int    UserId     { get; set; }
        public string? Caption    { get; set; }   // new text (null = keep existing)
        public string? ImageUrl   { get; set; }   // new media (null = keep existing)
        public string? Visibility { get; set; } = "Public";
        public string  PostType   { get; set; } = "POST"; // NEW: "POST" or "QUESTION"
    }

    public class LikeResponse
    {
        public bool   Success   { get; set; }
        public string Message   { get; set; } = string.Empty;
        public bool   IsLiked   { get; set; }
        public int    LikeCount { get; set; }
    }

    public class GetFeedRequest
    {
        public int? PostId           { get; set; }
        public int? UserId           { get; set; }
        public int? RequestingUserId { get; set; }
    }

    // ── Comment models ─────────────────────────────────────────
    public class AddCommentRequest
    {
        [Required] public int    PostId      { get; set; }
        [Required] public int    UserId      { get; set; }
        [Required] public string CommentText { get; set; } = string.Empty;
        public string PostType { get; set; } = "POST";
    }

    public class CommentDto
    {
        public int     CommentId   { get; set; }
        public int     PostId      { get; set; }
        public int     UserId      { get; set; }
        public string  CommentText { get; set; } = string.Empty;
        public string  Time        { get; set; } = string.Empty;
        public string  UserName    { get; set; } = string.Empty;
        public string? UserAvatar  { get; set; }
    }

    // ── Q&A Answer models ──────────────────────────────────────
    public class AddAnswerRequest
    {
        [Required] public int    QuestionId { get; set; }
        [Required] public int    UserId     { get; set; }
        [Required] public string AnswerText { get; set; } = string.Empty;
    }

    public class AnswerDto
    {
        public int     AnswerId    { get; set; }
        public int     QuestionId  { get; set; }
        public int     UserId      { get; set; }
        public string  AnswerText  { get; set; } = string.Empty;
        public string  Time        { get; set; } = string.Empty;
        public string  UserName    { get; set; } = string.Empty;
        public string? UserAvatar  { get; set; }
    }
}
