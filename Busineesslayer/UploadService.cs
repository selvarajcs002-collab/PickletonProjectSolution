using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PickleonProjectSolution.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;

namespace PickleonProjectSolution.Busineesslayer
{
    public class UploadService : IUploadService
    {
        private readonly string _baseUrl;
        private readonly ILogger<UploadService> _logger;
        private readonly IWebHostEnvironment _environment;

        public UploadService(IConfiguration configuration, ILogger<UploadService> logger, IWebHostEnvironment environment)
        {
            _baseUrl = configuration["App:BaseUrl"]?.TrimEnd('/') ?? "http://localhost:7296";
            _logger = logger;
            _environment = environment;
        }

        public async Task<SingleUploadResponse> UploadSingleAsync(IFormFile file, string fileType, int userId)
        {
            if (file == null || file.Length == 0)
            {
                return new SingleUploadResponse { Status = 0, Message = "File is empty" };
            }

            try
            {
                var extension = Path.GetExtension(file.FileName);
                var uniqueFileName = $"{Guid.NewGuid()}{extension}";
                
                // Path on server: wwwroot/uploads/{fileType}/{uniqueFileName}
                var relativePath = Path.Combine("uploads", fileType.ToLower(), uniqueFileName);
                var absolutePath = Path.Combine(_environment.ContentRootPath, "wwwroot", relativePath);

                // Ensure directory exists
                var directory = Path.GetDirectoryName(absolutePath);
                if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);

                using (var stream = new FileStream(absolutePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Return full URL: http://ip:port/uploads/filetype/filename.jpg
                var url = $"{_baseUrl}/{relativePath.Replace("\\", "/")}";

                return new SingleUploadResponse
                {
                    Status = 1,
                    Message = "Uploaded successfully to server",
                    FileType = fileType,
                    Url = url
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in local UploadSingleAsync for UserId: {UserId}", userId);
                return new SingleUploadResponse { Status = 0, Message = $"Local upload failed: {ex.Message}" };
            }
        }

        public async Task<MultipleUploadResponse> UploadMultipleAsync(List<IFormFile> files, string mediaType, int userId)
        {
            if (files == null || !files.Any())
            {
                return new MultipleUploadResponse { Status = 0, Message = "No files provided" };
            }

            var mediaGroupId = Guid.NewGuid();
            var uploadedFiles = new List<UploadedFileInfo>();

            try
            {
                foreach (var file in files)
                {
                    var result = await UploadSingleAsync(file, mediaType, userId);
                    if (result.Status == 1)
                    {
                        uploadedFiles.Add(new UploadedFileInfo
                        {
                            Type = file.ContentType.StartsWith("video", StringComparison.OrdinalIgnoreCase) ? "video" : "image",
                            Url = result.Url
                        });
                    }
                }

                return new MultipleUploadResponse
                {
                    Status = 1,
                    Message = "Uploaded successfully to server",
                    MediaGroupId = mediaGroupId,
                    Files = uploadedFiles
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in local UploadMultipleAsync for UserId: {UserId}", userId);
                return new MultipleUploadResponse { Status = 0, Message = $"Local upload failed: {ex.Message}" };
            }
        }
    }
}
