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
        [Required]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Recipient profile is required")]
        public string RecipientProfile { get; set; } = string.Empty;

        [Required(ErrorMessage = "Appreciation message is required")]
        public string Message { get; set; } = string.Empty;

        public string Visibility { get; set; } = "Public";
    }
}
