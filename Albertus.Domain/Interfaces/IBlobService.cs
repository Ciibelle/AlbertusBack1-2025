using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Albertus.Domain.Interfaces
{
    public interface IBlobService
    {
        Task<string> UploadFileAsync(IFormFile file, string? fileName = null);
        //Task<string> UploadFileAsync(string blobName, Stream stream, string? contentType = null);
        Task DeleteFileAsync(string fileUrl);
    }
}