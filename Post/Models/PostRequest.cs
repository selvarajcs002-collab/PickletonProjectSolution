namespace PickleonProjectSolution.Post.Models
{
    public class PostRequest
    {
        public int? PostId { get; set; }
        public int UserId { get; set; }
        public string? Caption { get; set; }
        public string? ImageUrl { get; set; }
        public string? Visibility { get; set; } = "Public";
    }
}
