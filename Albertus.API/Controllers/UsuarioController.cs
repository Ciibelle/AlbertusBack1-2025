using System.Text.RegularExpressions; // Usado para validação de email com expressões regulares
using Microsoft.AspNetCore.Mvc; // Necessário para trabalhar com controllers em APIs ASP.NET
using Albertus.Domain.DTOs; // DTOs (Data Transfer Objects) usados para transferência de dados
using Albertus.Domain.Interfaces; // Interfaces usadas no domínio do projeto

namespace Albertus.API.Controllers
{
    [ApiController] // Indica que esta classe é um controller de API
    [Route("api/[controller]")] // Define a rota base como "api/Usuario" (com base no nome da classe)
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService; // Injeção do serviço responsável pelas regras de usuário

        // Construtor que injeta a dependência do serviço
        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        // Endpoint: POST api/usuario/registrar
        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] UsuarioRegisterDTO dto)
        {
            // Validação inicial dos dados enviados
            if (dto == null || string.IsNullOrWhiteSpace(dto.email) || string.IsNullOrWhiteSpace(dto.senha))
            {
                return BadRequest(new { message = "Dados de cadastro inválidos", status = 400 });
            }

            // Validação do formato do e-mail
            if (!IsValidEmail(dto.email))
            {
                return BadRequest(new { message = "O formato do e-mail é inválido", status = 400 });
            }

            // Verifica se a senha tem pelo menos 8 caracteres
            if (dto.senha.Length < 8)
            {
                return BadRequest(new { message = "A senha deve ter pelo menos 8 caracteres", status = 400 });
            }

            // Verifica se as senhas são iguais
            if (dto.senha != dto.Confsenha)
            {
                return BadRequest(new { message = "As senhas não coincidem", status = 400 });
            }

            try
            {
                // Tenta registrar o usuário chamando o serviço
                var sucesso = await _usuarioService.RegistrarUsuarioAsync(dto);

                // Se o registro não for bem-sucedido, por causa do email já estar em uso
                if (!sucesso)
                {
                    return BadRequest(new { message = "Email já está em uso", status = 400 });
                }

                // Sucesso no cadastro
                return Ok(new { message = "Cadastro Realizado com Sucesso!", status = 200 });
            }
            catch (Exception ex)
            {
                // Retorna erro interno do servidor
                return StatusCode(500, new { message = "Erro Interno ao Cadastrar o Usuário.", detalhe = ex.Message, status = 500 });
            }
        }

        // Endpoint: POST api/usuario/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UsuarioLoginDTO dto)
        {
            // Valida se o email e a senha foram informados
            if (string.IsNullOrWhiteSpace(dto.email) || string.IsNullOrWhiteSpace(dto.senha))
            {
                return BadRequest(new { message = "Email e senha são obrigatórios", status = 400 });
            }

            // Valida o formato do email
            if (!IsValidEmail(dto.email))
            {
                return BadRequest(new { message = "O formato do e-mail é inválido", status = 400 });
            }

            var result = await _usuarioService.LoginUsuarioAsync(dto);

            if (result == null)
                return Unauthorized(new { message = "Email ou senha inválidos", status = 401 });

            return Ok(new
            {
                token = result.Token,
                isAdminProvisorio = result.CredencialProvisoriaADM,
                message = "Login realizado com sucesso!",
                status = 200
            });

            //// Tenta realizar o login
            //var token = await _usuarioService.LoginUsuarioAsync(dto);

            //// Se o login falhar (usuário ou senha inválidos)
            //if (token == null)
            //{
            //    return Unauthorized(new { message = "Email ou senha inválidos", status = 401 });
            //}

            //// Login bem-sucedido
            //return Ok(new { token, message = "Login Realizado com Sucesso!", status = 200 });
        }

        // Endpoint: GET api/usuario/perfil
        [HttpGet("perfil")]
        public async Task<IActionResult> GetPerfil()
        {
            // Obtém o email do usuário autenticado
            var emailUsuario = User.Identity?.Name;

            if (string.IsNullOrEmpty(emailUsuario))
                return Unauthorized(new { message = "Usuário não autenticado", status = 401 });

            // Busca os dados do usuário pelo email
            var usuario = await _usuarioService.ObterUsuarioPorEmailAsync(emailUsuario);

            if (usuario == null)
                return NotFound(new { message = "Usuário não encontrado", status = 404 });

            // Pega o primeiro nome e sua inicial
            var primeiroNome = usuario.nome?.Split(' ')[0] ?? "";
            var inicial = !string.IsNullOrEmpty(primeiroNome) ? char.ToUpper(primeiroNome[0]) : '?';

            // Retorna os dados do perfil
            return Ok(new
            {
                nome = primeiroNome,
                inicial = inicial,
                email = usuario.email
            });
        }
        ////////////
        [HttpPut("atualizar/{id}")]
        public async Task<IActionResult> AtualizarUsuario(Guid id, [FromBody] UsuarioUpdateDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.email) || string.IsNullOrWhiteSpace(dto.senha))
            {
                return BadRequest(new { message = "Dados de atualização inválidos", status = 400 });
            }

            if (!IsValidEmail(dto.email))
            {
                return BadRequest(new { message = "Formato de e-mail inválido", status = 400 });
            }

            if (dto.senha.Length < 8)
            {
                return BadRequest(new { message = "A senha deve ter pelo menos 8 caracteres", status = 400 });
            }

            // Atualiza os dados do usuário
            var sucesso = await _usuarioService.AtualizarUsuarioAsync(id, dto);
            if (!sucesso)
            {
                return BadRequest(new { message = "Erro ao atualizar o usuário. Verifique se o ID é válido ou se o e-mail já está em uso.", status = 400 });
            }

            // Busca os dados atualizados e gera novo token
            var usuarioAtualizado = await _usuarioService.ObterUsuarioPorIdAsync(id);
            var novoToken = _usuarioService.GerarToken(usuarioAtualizado);

            return Ok(new
            {
                message = "Atualização Realizada com Sucesso!",
                token = novoToken,
                status = 200
            });
        }
        ///////////

        // Função auxiliar privada para validar o formato do email usando Regex
        private bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email,
                @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
                RegexOptions.IgnoreCase);
        }
    }
}