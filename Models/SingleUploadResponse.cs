using System.Text.Json.Serialization;

namespace PickleonProjectSolution.Models
{
    public class SingleUploadResponse
    {
        [JsonPropertyName("status")]
        public int Status { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("fileType")]
        public string? FileType { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }
    }
}
