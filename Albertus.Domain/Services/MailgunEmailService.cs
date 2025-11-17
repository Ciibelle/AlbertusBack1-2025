using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Albertus.Domain.Services
{
    public class MailgunEmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _domain;
        private readonly string _baseUrl;

        public MailgunEmailService(IConfiguration configuration, HttpClient httpClient)
        {
            _configuration = configuration;
            _apiKey = configuration["MailgunSettings:ApiKey"];
            _domain = configuration["MailgunSettings:Domain"];
            _baseUrl = configuration["MailgunSettings:BaseUrl"];
            _httpClient = httpClient;

        // Configurar a autenticação HTTP Basic do HttpClient
        var authToken = Encoding.ASCII.GetBytes($"api:{_apiKey}");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Basic", Convert.ToBase64String(authToken)
            );
        }

        public async Task<bool> SendEmailAsync(string to, string subject, string textBody, string htmlBody)
        {
            var requestUrl = $"{_baseUrl}/v3/{_domain}/messages";

            var content = new MultipartFormDataContent
            {
                { new StringContent($"Mailgun Sandbox <postmaster@{_domain}>"), "from" },
                //{ new StringContent(to), "to", "Ana <sofiaantenor1418@gmail.com>" },
                { new StringContent(to), "to"},
                { new StringContent(subject), "subject", "Confirmação de Email Albertus" },
                { new StringContent(textBody), "text", "Olá" },
                { new StringContent(htmlBody), "html" }
            };

            var response = await _httpClient.PostAsync(requestUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Erro ao enviar e-mail: {error}");
            }

            return response.IsSuccessStatusCode;
        }
    }
}