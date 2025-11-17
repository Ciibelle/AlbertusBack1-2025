//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Threading.Tasks;
//using Albertus.Domain.DTOs;
//using Azure;
//using Azure.AI.ContentSafety;
//using Azure.AI.ContentSafety.Models;
//using Microsoft.Extensions.Configuration;

//namespace Albertus.Infrastructure.Services
//{
//    public class ContentSafetyService
//    {
//        private readonly ContentSafetyClient _client;

//        public ContentSafetyService(IConfiguration configuration)
//        {
//            var endpoint = configuration["AzureContentSafety:Endpoint"];
//            var key = configuration["AzureContentSafety:Key"];
//            _client = new ContentSafetyClient(new Uri(endpoint), new AzureKeyCredential(key));
//        }

//        public async Task<ImageAnalysisResultDTO> AnalyzeImageAsync(Stream imageStream)
//        {
//            var resultDto = new ImageAnalysisResultDTO();

//            try
//            {
//                var options = new AnalyzeImageOptions(BinaryData.FromStream(imageStream));

//                var response = await _client.AnalyzeImageAsync(options);
//                var analysis = response.Value;

//                foreach (var cat in analysis.CategoriesAnalysis)
//                {
//                    resultDto.Categories[cat.Category.ToString()] = (int)cat.Severity;
//                }

//                return resultDto;
//            }
//            catch (Exception ex)
//            {
//                resultDto.Error = ex.Message;
//                return resultDto;
//            }
//        }
//    }
//}