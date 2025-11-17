using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Albertus.Domain.DTOs;
using Albertus.Domain.Interfaces;
using Albertus.Domain.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace Albertus.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        private readonly ILogger<UsuarioController> _logger;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

        public UsuarioController(IUsuarioService usuarioService, ILogger<UsuarioController> logger, IEmailService emailService, IConfiguration configuration)
        {
            _usuarioService = usuarioService;
            _logger = logger;
            _emailService = emailService;
            _configuration = configuration;
        }

        [HttpPost("registrar")]
        [Authorize(Roles = "1,2")]
        public async Task<IActionResult> Registrar([FromBody] UsuarioRegisterDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Nome))
                return BadRequest(new { message = "Nome e email são obrigatórios", status = 400 });

            if (!IsValidEmail(dto.Email))
                return BadRequest(new { message = "Formato de e-mail inválido", status = 400 });

            try
            {
                var usuarioCriado = await _usuarioService.RegistrarUsuarioAsync(dto);
                if (usuarioCriado == null)
                    return BadRequest(new { message = "Não foi possível cadastrar. Email pode já estar em uso.", status = 400 });

                // --- INÍCIO DA LÓGICA DE ENVIO DE E-MAIL ---

                // Pega a URL de login da configuração (Melhor prática em API)
                // Certifique-se de que "App:ClientLoginUrl" está configurado no appsettings.json
                var loginUrl = _configuration["App:ClientLoginUrl"] ?? "URL_DE_LOGIN_NAO_CONFIGURADA";
                var subject = $"✨ Bem-vindo(a) à Família Albertus, {usuarioCriado.Nome.Split(' ')[0]}!";

                var html = $@"
                    <html><body>
                        <h1>Seu Acesso ao Sistema Albertus foi Criado!</h1>
                        <p>Prezado(a) **{usuarioCriado.Nome}**,</p>
                        <p>É com satisfação que confirmamos seu cadastro no sistema interno da Albertus Materiais de Construção.</p>
                        
                        <h2>Detalhes do seu Acesso:</h2>
                        <ul>
                            <li><strong>Usuário (E-mail):</strong> <code>{usuarioCriado.Email}</code></li>
                            <li><strong>Senha Provisória:</strong> <code>{usuarioCriado.SenhaProvisoria}</code></li>
                        </ul>
                        
                        <p>Clique no link abaixo para configurar sua senha definitiva:</p>
                        <p><a href='{loginUrl}' style='padding: 10px 20px; background-color: #FFC107; color: #333; text-decoration: none; border-radius: 5px; display: inline-block;'>Acessar Sistema Albertus</a></p>
                    </body></html>
                ";

                var text = $"Bem-vindo(a) à Albertus! Usuário: {usuarioCriado.Email}. Senha Provisória: {usuarioCriado.SenhaProvisoria}. Acesse: {loginUrl}";

                // 3. CHAMA O SERVIÇO DE E-MAIL (IMPLEMENTADO COM MAILGUN)
                var emailSent = await _emailService.SendEmailAsync(
                    to: usuarioCriado.Email,
                    subject: subject,
                    textBody: text,
                    htmlBody: html
                );

                // Loga se houver falha no envio de e-mail (O cadastro ainda é um sucesso)
                if (!emailSent)
                {
                    _logger.LogWarning($"Falha no envio do e-mail de boas-vindas para o usuário {usuarioCriado.Email}. Cadastro realizado com sucesso.");
                    // Podemos adicionar uma mensagem de aviso ao corpo de retorno
                    return Ok(new
                    {
                        message = "Usuário cadastrado com sucesso, mas houve uma falha ao enviar o e-mail de notificação. As credenciais devem ser comunicadas manualmente.",
                        usuario = new
                        {
                            id = usuarioCriado.Id,
                            nome = usuarioCriado.Nome,
                            email = usuarioCriado.Email,
                            perfil = usuarioCriado.Perfil
                        },
                        // *AVISO: Não retornar a senha provisória se o e-mail falhou, a menos que o admin precise dela.*
                        // Aqui, retornamos para manter o fluxo atual, mas com aviso.
                        senhaProvisoria = usuarioCriado.SenhaProvisoria,
                        status = 200,
                        emailStatus = "failed"
                    });
                }

                // --- FIM DA LÓGICA DE ENVIO DE E-MAIL ---

                return Ok(new
                {
                    message = "Usuário cadastrado com sucesso! E-mail de boas-vindas enviado.",
                    usuario = new
                    {
                        id = usuarioCriado.Id,
                        nome = usuarioCriado.Nome,
                        email = usuarioCriado.Email,
                        perfil = usuarioCriado.Perfil
                    },
                    senhaProvisoria = usuarioCriado.SenhaProvisoria,
                    status = 200,
                    emailStatus = "sent"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao cadastrar usuário.");
                return StatusCode(500, new { message = "Erro interno ao cadastrar usuário.", detalhe = ex.Message, status = 500 });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UsuarioLoginDTO dto)
        {
            try
            {
                var result = await _usuarioService.LoginUsuarioAsync(dto);

                if (result == null)
                    return Unauthorized(new { message = "Email ou senha inválidos", status = 401 });

                return Ok(new
                {
                    token = result.Token,
                    nome = result.Nome,
                    perfil = result.Perfil,
                    senhaProvisoria = result.SenhaProvisoria,
                    dadosConfirmados = result.DadosConfirmados,
                    message = "Login realizado com sucesso!",
                    status = 200
                });
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
        }

        [HttpPost("verificar-semelhantes")]
        [Authorize(Roles = "1,2")]
        public async Task<IActionResult> VerificarSemelhantes([FromBody] UsuarioRegisterDTO dto)
        {
            var similares = await _usuarioService.VerificarSemelhantesAsync(dto.Nome, dto.Email, dto.Perfil);
            return Ok(similares);
        }

        [HttpGet("perfil")]
        [Authorize]
        public async Task<IActionResult> GetPerfil()
        {
            var emailUsuario = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(emailUsuario))
                return Unauthorized(new { message = "Usuário não autenticado", status = 401 });

            var usuario = await _usuarioService.ObterUsuarioPorEmailAsync(emailUsuario);
            if (usuario == null)
                return NotFound(new { message = "Usuário não encontrado", status = 404 });

            var primeiroNome = usuario.Nome?.Split(' ')[0] ?? "";
            var inicial = !string.IsNullOrEmpty(primeiroNome) ? char.ToUpper(primeiroNome[0]) : '?';

            return Ok(new
            {
                nome = primeiroNome,
                inicial = inicial,
                email = usuario.Email,
                perfil = usuario.Perfil
            });
        }

        //[HttpGet("paginado")]
        //[Authorize(Roles = "1,2")]
        //public async Task<IActionResult> ListarPaginado([FromQuery] int pagina = 1, [FromQuery] int quantidade = 10)
        //{
        //    var idClaim = User?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        //    Guid? idUsuarioLogado = Guid.TryParse(idClaim, out var id) ? id : null;

        //    var resultado = await _usuarioService.ListarPaginadoAsync(pagina, quantidade, idUsuarioLogado);
        //    return Ok(resultado);
        //}

        [HttpGet("paginado")]
        [Authorize(Roles = "1,2")]
        public async Task<IActionResult> ListarPaginado([FromQuery] int pagina = 1, [FromQuery] int quantidade = 10)
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var perfilClaim = User.FindFirst(ClaimTypes.Role)?.Value;

            if (idClaim == null || perfilClaim == null)
                return Unauthorized();

            Guid? idUsuarioLogado = Guid.TryParse(idClaim, out var id) ? id : null;
            int perfilUsuarioLogado = int.Parse(perfilClaim);

            var resultado = await _usuarioService.ListarPaginadoAsync(pagina, quantidade, idUsuarioLogado, perfilUsuarioLogado);
            return Ok(resultado);
        }

        //[HttpGet("desativados")]
        //[Authorize(Roles = "1,2")]
        //public async Task<IActionResult> ListarDesativados([FromQuery] int pagina = 1, [FromQuery] int quantidade = 10)
        //{
        //    var resultado = await _usuarioService.ListarDesativadosAsync(pagina, quantidade);
        //    return Ok(resultado);
        //}

        [HttpGet("desativados")]
        [Authorize(Roles = "1,2")]
        public async Task<IActionResult> ListarDesativados([FromQuery] int pagina = 1, [FromQuery] int quantidade = 10)
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var perfilClaim = User.FindFirst(ClaimTypes.Role)?.Value;

            if (idClaim == null || perfilClaim == null)
                return Unauthorized();

            Guid? idUsuarioLogado = Guid.TryParse(idClaim, out var id) ? id : null;
            int perfilUsuarioLogado = int.Parse(perfilClaim);

            var resultado = await _usuarioService.ListarDesativadosAsync(pagina, quantidade, idUsuarioLogado, perfilUsuarioLogado);
            return Ok(resultado);
        }

        [HttpGet("todos")]
        [Authorize(Roles = "1,2")]
        public async Task<IActionResult> Listar()
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var perfilClaim = User.FindFirst(ClaimTypes.Role)?.Value;

            if (idClaim == null || perfilClaim == null)
                return Unauthorized();

            Guid? idUsuarioLogado = Guid.TryParse(idClaim, out var id) ? id : null;
            int perfilUsuarioLogado = int.Parse(perfilClaim);

            var usuarios = await _usuarioService.ListarTodosAsync(
                idUsuarioLogado,
                perfilUsuarioLogado
            );

            return Ok(usuarios);
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = "1,2")]
        public async Task<IActionResult> ObterPorId(Guid id)
        {
            var usuario = await _usuarioService.ObterUsuarioPorIdAsync(id);
            if (usuario == null)
                return NotFound(new { message = "Usuário não encontrado", status = 404 });

            return Ok(usuario);
        }

        [HttpPut("atualizar/{id:guid}")]
        [Authorize(Roles = "1,2")]
        public async Task<IActionResult> AtualizarUsuario(Guid id, [FromBody] UsuarioUpdateDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest(new { message = "Dados inválidos para atualização", status = 400 });

            if (!IsValidEmail(dto.Email))
                return BadRequest(new { message = "Formato de e-mail inválido", status = 400 });

            var sucesso = await _usuarioService.AtualizarUsuarioAsync(id, dto);
            if (!sucesso)
                return BadRequest(new { message = "Erro ao atualizar usuário. ID inválido ou email já em uso.", status = 400 });

            return Ok(new { message = "Usuário atualizado com sucesso!", status = 200 });
        }

        [HttpPost("primeiro-acesso")]
        [Authorize]
        public async Task<IActionResult> PrimeiroAcesso([FromBody] UsuarioUpdatePrimeiroAcessoDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Senha) || string.IsNullOrWhiteSpace(dto.ConfSenha))
                return BadRequest(new { message = "Dados inválidos", status = 400 });

            if (dto.Senha.Length < 8)
                return BadRequest(new { message = "A senha deve ter pelo menos 8 caracteres", status = 400 });

            if (dto.Senha != dto.ConfSenha)
                return BadRequest(new { message = "As senhas não coincidem", status = 400 });

            var idClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(idClaim) || !Guid.TryParse(idClaim, out var userId))
                return Unauthorized(new { message = "Usuário não autenticado corretamente", status = 401 });

            var usuarioAtualizado = await _usuarioService.AtualizarPrimeiroAcessoAsync(userId, dto);
            if (usuarioAtualizado == null)
                return BadRequest(new { message = "Não foi possível atualizar o usuário", status = 400 });

            var novoToken = _usuarioService.GerarToken(usuarioAtualizado);

            return Ok(new
            {
                message = "Primeiro acesso concluído com sucesso!",
                token = novoToken,
                status = 200
            });
        }

        [HttpPatch("{id}")]
        [Authorize(Roles = "1,2")]
        public async Task<IActionResult> AtivarOuDesativar(Guid id)
        {
            await _usuarioService.AtivarOuDesativarAsync(id);
            return Ok(new { mensagem = "Status do usuário atualizado com sucesso." });
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return Regex.IsMatch(email,
                @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
                RegexOptions.IgnoreCase);
        }
    }
}