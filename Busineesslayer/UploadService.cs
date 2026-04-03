using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PickleonProjectSolution.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace PickleonProjectSolution.Busineesslayer
{
    public class UploadService : IUploadService
    {
        private readonly string _supabaseUrl;
        private readonly string _serviceRoleKey;
        private readonly HttpClient _httpClient;
        private readonly ILogger<UploadService> _logger;

        public UploadService(IConfiguration configuration, HttpClient httpClient, ILogger<UploadService> logger)
        {
            _supabaseUrl = configuration["Supabase:Url"] ?? throw new ArgumentNullException("Supabase:Url not configured");
            _serviceRoleKey = configuration["Supabase:Key"] ?? throw new ArgumentNullException("Supabase:Key not configured");
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<SingleUploadResponse> UploadSingleAsync(IFormFile file, string fileType, int userId)
        {
            if (file == null || file.Length == 0)
            {
                return new SingleUploadResponse { Status = 0, Message = "File is empty" };
            }

            string bucket = fileType.ToLower() switch
            {
                "profile" => "Profile_Image_Bucket",
                "cover" => "Background_image_Bucket",
                _ => throw new ArgumentException("Invalid fileType. Use 'profile' or 'cover'.")
            };

            try
            {
                // Structured naming: {userId}/{fileType}/{uniqueFileName}
                var extension = Path.GetExtension(file.FileName);
                var uniqueFileName = $"{Guid.NewGuid()}{extension}";
                var filePath = $"{userId}/{fileType.ToLower()}/{uniqueFileName}";

                var url = await UploadToSupabaseAsync(file, bucket, filePath);

                return new SingleUploadResponse
                {
                    Status = 1,
                    Message = "Uploaded",
                    FileType = fileType,
                    Url = url
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in UploadSingleAsync for UserId: {UserId}", userId);
                return new SingleUploadResponse { Status = 0, Message = $"Upload failed: {ex.Message}" };
            }
        }

        public async Task<MultipleUploadResponse> UploadMultipleAsync(List<IFormFile> files, string mediaType, int userId)
        {
            if (files == null || !files.Any())
            {
                return new MultipleUploadResponse { Status = 0, Message = "No files provided" };
            }

            string bucket = mediaType.ToLower() switch
            {
                "profile_add" => "Profile_Add_Bucket",
                _ => throw new ArgumentException("Invalid mediaType. Use 'profile_add'.")
            };

            var mediaGroupId = Guid.NewGuid();
            var uploadTasks = files.Select(file => UploadAndMapFileInfoAsync(file, bucket, userId, mediaGroupId)).ToList();

            try
            {
                // Parallel upload orchestration
                var uploadedFiles = await Task.WhenAll(uploadTasks);

                return new MultipleUploadResponse
                {
                    Status = 1,
                    Message = "Uploaded",
                    MediaGroupId = mediaGroupId,
                    Files = uploadedFiles.ToList()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in UploadMultipleAsync for UserId: {UserId}", userId);
                return new MultipleUploadResponse { Status = 0, Message = $"At least one upload failed: {ex.Message}" };
            }
        }

        private async Task<string> UploadToSupabaseAsync(IFormFile file, string bucket, string filePath)
        {
            var uploadUrl = $"{_supabaseUrl.TrimEnd('/')}/storage/v1/object/{bucket}/{filePath}";

            using var request = new HttpRequestMessage(HttpMethod.Post, uploadUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _serviceRoleKey);
            request.Headers.Add("apikey", _serviceRoleKey);
            
            using var stream = file.OpenReadStream();
            var content = new StreamContent(stream);
            content.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
            request.Content = content;

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Supabase API error: {response.StatusCode} - {errorContent}");
            }

            return $"{_supabaseUrl.TrimEnd('/')}/storage/v1/object/public/{bucket}/{filePath}";
        }

        private async Task<UploadedFileInfo> UploadAndMapFileInfoAsync(IFormFile file, string bucket, int userId, Guid mediaGroupId)
        {
            // Structured naming: {userId}/{mediaGroupId}/{uniqueFileName}
            var extension = Path.GetExtension(file.FileName);
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = $"{userId}/{mediaGroupId}/{uniqueFileName}";

            var url = await UploadToSupabaseAsync(file, bucket, filePath);

            return new UploadedFileInfo
            {
                Type = file.ContentType.StartsWith("video", StringComparison.OrdinalIgnoreCase) ? "video" : "image",
                Url = url
            };
        }
    }
}
