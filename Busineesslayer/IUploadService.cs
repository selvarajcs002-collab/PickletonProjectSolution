using Microsoft.AspNetCore.Http;
using PickleonProjectSolution.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PickleonProjectSolution.Busineesslayer
{
    public interface IUploadService
    {
        Task<SingleUploadResponse> UploadSingleAsync(IFormFile file, string fileType, int userId);
        Task<MultipleUploadResponse> UploadMultipleAsync(List<IFormFile> files, string mediaType, int userId);

    }
}
