using System.ComponentModel.DataAnnotations;

namespace PickleonProjectSolution.Post.Models
{
    public class PostUpdateRequest
    {
        [Required]
        public int PostId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "UserId must be greater than 0")]
        public int UserId { get; set; }

        [MaxLength(1000, ErrorMessage = "Caption cannot exceed 1000 characters")]
        public string? Caption { get; set; }

        [Url(ErrorMessage = "Invalid ImageUrl")]
        public string? ImageUrl { get; set; }

        [RegularExpression("^(Public|Private)$", ErrorMessage = "Visibility must be 'Public' or 'Private'")]
        public string? Visibility { get; set; }
    }
}
