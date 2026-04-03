using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PickleonProjectSolution.Models
{
    public class MultipleUploadResponse
    {
        [JsonPropertyName("status")]
        public int Status { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("mediaGroupId")]
        public Guid? MediaGroupId { get; set; }

        [JsonPropertyName("files")]
        public List<UploadedFileInfo> Files { get; set; } = new List<UploadedFileInfo>();
    }

    public class UploadedFileInfo
    {
        [JsonPropertyName("type")]
        public string? Type { get; set; } // image or video

        [JsonPropertyName("url")]
        public string? Url { get; set; }
    }
}
