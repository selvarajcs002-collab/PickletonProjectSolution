namespace PickleonProjectSolution.Post.Models
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string? Name { get; set; }
        public string? Avatar { get; set; }
        public bool IsPro { get; set; }
        public string? Location { get; set; }
    }
}
