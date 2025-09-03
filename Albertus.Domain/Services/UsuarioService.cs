using Albertus.Domain.DTOs;                    // Importa os DTOs de entrada de dados
using Albertus.Domain.Interfaces;              // Importa a interface de serviço
using Albertus.Domain.Models;                  // Importa o modelo de domínio Usuario
using Microsoft.Extensions.Configuration;      // Para acessar configurações da aplicação (appsettings.json)
using Microsoft.IdentityModel.Tokens;          // Para manipular tokens de segurança
using System.IdentityModel.Tokens.Jwt;         // Para gerar tokens JWT
using System.Security.Claims;                  // Para definir as claims do JWT
using System.Text;                             // Para converter string para bytes (encoding)

namespace Albertus.Domain.Services
{
    // Implementação da interface IUsuarioService
    public class UsuarioService : IUsuarioService
    {
        // Injeção de dependência dos repositórios e das configurações
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IConfiguration _configuration;

        // Construtor da classe
        public UsuarioService(IUsuarioRepository usuarioRepository, IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _configuration = configuration;
        }

        // Método para registrar um novo usuário
        public async Task<bool> RegistrarUsuarioAsync(UsuarioRegisterDTO usuarioRegisterDTO)
        {
            // Verifica se o email já está cadastrado
            var usuarioExistente = await _usuarioRepository.BuscarPorEmailAsync(usuarioRegisterDTO.email);
            if (usuarioExistente != null)
                return false; // Já existe usuário com esse email

            // Gera o hash da senha para não armazenar a senha em texto puro
            var senhaHash = BCrypt.Net.BCrypt.HashPassword(usuarioRegisterDTO.senha);

            // Cria uma nova instância do usuário
            var novoUsuario = new Usuario
            {
                Id = Guid.NewGuid(),                  // Gera um ID único
                nome = usuarioRegisterDTO.nome,
                email = usuarioRegisterDTO.email,
                senhaHash = senhaHash
            };

            // Adiciona o novo usuário ao repositório (banco de dados)
            await _usuarioRepository.AdicionarAsync(novoUsuario);
            return true;
        }

        // Método para login do usuário
        public async Task<LoginResponseDTO> LoginUsuarioAsync(UsuarioLoginDTO usuarioLoginDTO)
        {
            // Busca o usuário pelo email
            var usuario = await _usuarioRepository.BuscarPorEmailAsync(usuarioLoginDTO.email);
            if (usuario == null)
                return null; // Usuário não encontrado

            // Verifica se a senha informada é válida
            var senhaValida = BCrypt.Net.BCrypt.Verify(usuarioLoginDTO.senha, usuario.senhaHash);
            if (!senhaValida)
                return null; // Senha incorreta

            // Verifica se é admin com credenciais provisórias
            bool isAdminProvisorio = usuario.email == "admin@admin.com" && usuarioLoginDTO.senha == "Admin@123";

            // Geração do token JWT
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]); // Pega a chave secreta do appsettings.json

            // Define as informações (claims) que estarão no token
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()), // ID do usuário
                    new Claim(ClaimTypes.Email, usuario.email),                  // Email do usuário
                    new Claim("name", usuario.nome),                             // Nome do usuário
                    new Claim(ClaimTypes.Role, usuario.perfil.ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(3),      // Tempo de expiração do token
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),          // Chave de assinatura
                    SecurityAlgorithms.HmacSha256Signature  // Algoritmo de criptografia
                )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            string tokenString = tokenHandler.WriteToken(token);

            return new LoginResponseDTO
            {
                Token = tokenString,
                CredencialProvisoriaADM = isAdminProvisorio
            };
        }

        // Método para buscar usuário por email
        public async Task<Usuario?> ObterUsuarioPorEmailAsync(string email)
        {
            return await _usuarioRepository.BuscarPorEmailAsync(email);
        }

        public async Task<Usuario?> ObterUsuarioPorIdAsync(Guid id)
        {
            return await _usuarioRepository.BuscarPorIdAsync(id);
        }

        public string GerarToken(Usuario usuario)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Email, usuario.email),
            new Claim("name", usuario.nome),
            new Claim(ClaimTypes.Role, usuario.perfil.ToString())
        }),
                Expires = DateTime.UtcNow.AddHours(3),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        /////////
        public async Task<bool> AtualizarUsuarioAsync(Guid id, UsuarioUpdateDTO dto)
        {
            var usuario = await _usuarioRepository.BuscarPorIdAsync(id);
            if (usuario == null)
                return false;

            if (dto.senha != dto.confSenha)
                return false;

            usuario.nome = dto.nome;
            usuario.email = dto.email;
            usuario.senhaHash = BCrypt.Net.BCrypt.HashPassword(dto.senha);

            await _usuarioRepository.AtualizarUsuarioAsync(usuario);
            return true;
        }
        //////////
    }
}