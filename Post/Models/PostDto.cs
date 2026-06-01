using System;

namespace PickleonProjectSolution.Post.Models
{
    public class PostDto
    {
        public string? PostId { get; set; }
        public UserDto? User { get; set; }
        public string? Content { get; set; }
        public string? ImageUrl { get; set; }
        public int Likes { get; set; }
        public int Comments { get; set; }
        public int Shares { get; set; }
        public string? Time { get; set; }
        public string? Visibility { get; set; }
        public bool IsLikedByMe { get; set; }
        public bool IsPinnedByMe { get; set; }
        /// <summary>"post" | "question" | "appreciation" — mapped from sp_manage_posts PostType column</summary>
        public string PostType { get; set; } = "post";
        public string? RecipientName { get; set; }
        public int? RecipientId { get; set; }
    }
}
