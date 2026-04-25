using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PickleonProjectSolution.Busineesslayer;
using PickleonProjectSolution.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PickleonProjectSolution.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly IUploadService _uploadService;
        private readonly UserProfileImageService _userProfileImageService;
        private readonly ILogger<UploadController> _logger;

        public UploadController(IUploadService uploadService, ILogger<UploadController> logger, UserProfileImageService userProfileImageService)
        {
            _uploadService = uploadService;
            _userProfileImageService = userProfileImageService;
            _logger = logger;
        }

        /// <summary>
        /// Single Upload for Profile and Cover images.
        /// </summary>
        /// <param name="file">The file to upload.</param>
        /// <param name="fileType">Type: 'profile' or 'cover'.</param>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>Status and public URL.</returns>
        [HttpPost("single")]
        public async Task<IActionResult> UploadSingle(IFormFile file, [FromForm] string fileType, [FromForm] int userId)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new SingleUploadResponse { Status = 0, Message = "No file uploaded." });
            }

            if (userId <= 0)
            {
                return BadRequest(new SingleUploadResponse { Status = 0, Message = "UserId is required." });
            }

            try
            {
                var result = await _uploadService.UploadSingleAsync(file, fileType, userId);
                
                if (result.Status == 1)
                {
                    return Ok(result);
                }
                else
                {
                    return StatusCode(500, result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in UploadController.UploadSingle for UserId: {UserId}", userId);
                return StatusCode(500, new SingleUploadResponse { Status = 0, Message = "An internal server error occurred." });
            }
        }

        /// <summary>
        /// Multiple Upload for Step 3 media (images/videos).
        /// </summary>
        /// <param name="files">List of files to upload.</param>
        /// <param name="mediaType">Type: 'profile_add'.</param>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>Status, MediaGroupId, and list of file details.</returns>
        [HttpPost("multiple")]
        public async Task<IActionResult> UploadMultiple(List<IFormFile> files, [FromForm] string mediaType, [FromForm] int userId)
        {
            if (files == null || files.Count == 0)
            {
                return BadRequest(new MultipleUploadResponse { Status = 0, Message = "No files uploaded." });
            }

            if (userId <= 0)
            {
                return BadRequest(new MultipleUploadResponse { Status = 0, Message = "UserId is required." });
            }

            try
            {
                var result = await _uploadService.UploadMultipleAsync(files, mediaType, userId);
                
                if (result.Status == 1)
                {
                    return Ok(result);
                }
                else
                {
                    return StatusCode(500, result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in UploadController.UploadMultiple for UserId: {UserId}", userId);
                return StatusCode(500, new MultipleUploadResponse { Status = 0, Message = "An internal server error occurred." });
            }
        }


        [HttpPost("upload-images")]
        public async Task<IActionResult> UploadImages(
                                                      long userId,
                                                      IFormFile profileImage,
                                                      IFormFile backgroundImage)
        {
            var result = await _userProfileImageService
                .UploadImages(userId, profileImage, backgroundImage);

            return Ok(result);
        }

        [HttpPost("upload-additional-images")]
        public async Task<IActionResult> UploadAdditionalImages(
                                                                long userId,
                                                                List<IFormFile> files)
        {
            if (files == null || files.Count == 0)
                return BadRequest("No files uploaded");

            var result = await _userProfileImageService
                .UploadAdditionalImages(userId, files);

            return Ok(result);
        }
    }
}
