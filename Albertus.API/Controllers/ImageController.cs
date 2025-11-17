//using Albertus.Domain.Interfaces;
//using Azure.AI.ContentSafety;
//using Azure;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Azure.AI.ContentSafety;
//using System.IO;
//using Albertus.Domain.DTOs;
//using Azure.AI.ContentSafety.Models;

//namespace Albertus.API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class ImageController : ControllerBase
//    {
//        private readonly ContentSafetyClient _contentSafetyClient;
//        private readonly IBlobService _blobStorageService;

//        // Injeção de Dependência no Construtor
//        public ImageController(ContentSafetyClient contentSafetyClient, IBlobService blobStorageService)
//        {
//            _contentSafetyClient = contentSafetyClient;
//            _blobStorageService = blobStorageService;
//        }

//        [HttpPost("upload-secure")]
//        [DisableRequestSizeLimit] // Opcional: permite uploads maiores
//        public async Task<IActionResult> UploadSecureImage([FromForm] IFormFile file)
//        {
//            if (file == null || file.Length == 0)
//            {
//                return BadRequest("O arquivo não foi enviado.");
//            }

//            // 1. Converter IFormFile para MemoryStream para análise
//            using var ms = new MemoryStream();
//            await file.CopyToAsync(ms);

//            // CUIDADO: Cria um novo ImageData a partir do array de bytes do MemoryStream.
//            // O MemoryStream original (ms) PODE ser reutilizado no upload se a posição for resetada.
//            var imageBinaryData = new ImageData(BinaryData.FromBytes(ms.ToArray()));

//            // 2. Opções de análise
//            var analyzeOptions = new AnalyzeImageOptions(imageBinaryData);

//            // 3. Chamar a API do Content Safety
//            Response<AnalyzeImageResult> response;
//            try
//            {
//                response = await _contentSafetyClient.AnalyzeImageAsync(analyzeOptions);
//            }
//            catch (RequestFailedException ex)
//            {
//                // Erro de comunicação com o serviço Azure AI Content Safety
//                return StatusCode(500, new { Message = "Erro no serviço de segurança de conteúdo.", Details = ex.Message });
//            }

//            // 4. Verificar os resultados
//            const int severityThreshold = 2; // Severidade 2 ou superior é rejeitada

//            var isSensitive =
//                response.Value.SexualResult.Severity > severityThreshold ||
//                response.Value.ViolenceResult.Severity > severityThreshold ||
//                response.Value.HateResult.Severity > severityThreshold ||
//                response.Value.SelfHarmResult.Severity > severityThreshold;

//            if (isSensitive)
//            {
//                // Imagem reprovada
//                return BadRequest(new { Message = "A imagem contém conteúdo sensível e não pode ser cadastrada.", Details = response.Value });
//            }

//            // 5. Imagem APROVADA: Fazer o upload para o Azure Blob Storage
//            // Usamos a sobrecarga que aceita Stream
//            // Nota: O nome do blob é gerado dentro do BlobService
//            var blobName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

//            // AQUI usamos o novo método que aceita Stream!
//            var blobUrl = await _blobStorageService.UploadFileAsync(blobName, ms, file.ContentType);

//            return Ok(new { Message = "Imagem cadastrada com sucesso!", Url = blobUrl, Analysis = response.Value });
//        }
//    }
//}

