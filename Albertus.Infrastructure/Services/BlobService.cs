using Albertus.Domain.Interfaces;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Albertus.Infrastructure.Services
{
    public class BlobService : IBlobService
    {
        private readonly string _connectionString;
        private readonly string _containerName;

        public BlobService(IConfiguration configuration)
        {
            _connectionString = configuration["AzureStorage:ConnectionString"];
            _containerName = configuration["AzureStorage:ContainerName"];
        }

        //public async Task<string> UploadFileAsync(string blobName, Stream stream, string? contentType = null)
        //{
        //    var blobServiceClient = new BlobServiceClient(_connectionString);
        //    var containerClient = blobServiceClient.GetBlobContainerClient(_containerName);
        //    await containerClient.CreateIfNotExistsAsync();
        //    await containerClient.SetAccessPolicyAsync(PublicAccessType.Blob);

        //    var blobClient = containerClient.GetBlobClient(blobName);

        //    var headers = new BlobHttpHeaders
        //    {
        //        ContentType = contentType ?? "application/octet-stream" // Use um ContentType padrão se não for fornecido
        //    };

        //    // Reseta a posição do stream para o início antes de fazer o upload
        //    stream.Position = 0;

        //    await blobClient.UploadAsync(stream, new BlobUploadOptions
        //    {
        //        HttpHeaders = headers
        //    });

        //    return blobClient.Uri.ToString();
        //}

        // Faz upload de um arquivo para o Azure Blob e retorna a URL pública
        public async Task<string> UploadFileAsync(IFormFile file, string? fileName = null)
        {
            var blobServiceClient = new BlobServiceClient(_connectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient(_containerName);
            await containerClient.CreateIfNotExistsAsync();

            await containerClient.SetAccessPolicyAsync(PublicAccessType.Blob);

            // Se passar um nome fixo, ele usa; senão, cria GUID
            var blobName = fileName ?? Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var blobClient = containerClient.GetBlobClient(blobName);

            var headers = new BlobHttpHeaders
            {
                ContentType = file.ContentType
            };

            using (var stream = file.OpenReadStream())
            {
                // Aqui sobrescreve se já existir o blob com o mesmo nome
                await blobClient.UploadAsync(stream, new BlobUploadOptions
                {
                    HttpHeaders = headers
                });
            }

            return blobClient.Uri.ToString();
        }

        // Exclui um arquivo do Azure Blob a partir da URL
        public async Task DeleteFileAsync(string fileUrl)
        {
            if (string.IsNullOrWhiteSpace(fileUrl))
                return;

            var blobServiceClient = new BlobServiceClient(_connectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient(_containerName);

            // Pega o caminho relativo do blob (sem o host nem container)
            var uri = new Uri(fileUrl);
            var blobName = uri.Segments.Length > 2
                ? string.Join("", uri.Segments.Skip(2)) // ignora "/<container>/"
                : uri.Segments.Last();

            var blobClient = containerClient.GetBlobClient(blobName);

            await blobClient.DeleteIfExistsAsync();
        }
    }
}