using Albertus.Domain.DTOs;
using Albertus.Domain.Interfaces;
using Albertus.Domain.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Albertus.Domain.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IConfiguration _configuration;

        public UsuarioService(IUsuarioRepository usuarioRepository, IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _configuration = configuration;
        }

        // ---------------------- CADASTRO ----------------------
        public async Task<UsuarioRegisterResponseDTO?> RegistrarUsuarioAsync(UsuarioRegisterDTO usuarioRegisterDTO)
        {
            var usuarioExistente = await _usuarioRepository.BuscarPorEmailAsync(usuarioRegisterDTO.Email);
            if (usuarioExistente != null)
                return null;

            string senhaProvisoria = GerarSenhaProvisoria();

            var novoUsuario = new Usuario
            {
                Id = Guid.NewGuid(),
                Nome = usuarioRegisterDTO.Nome,
                Email = usuarioRegisterDTO.Email,
                SenhaHash = BCrypt.Net.BCrypt.HashPassword(senhaProvisoria),
                Perfil = (PerfilUsuario)usuarioRegisterDTO.Perfil,
                SenhaProvisoria = true,
                Ativo = true,
                DadosConfirmados = usuarioRegisterDTO.Perfil == 1 ? false : true // AdminMaster = 1
            };

            await _usuarioRepository.AdicionarAsync(novoUsuario);

            return new UsuarioRegisterResponseDTO
            {
                Id = novoUsuario.Id,
                Nome = novoUsuario.Nome,
                Email = novoUsuario.Email,
                Perfil = (int)novoUsuario.Perfil,
                SenhaProvisoria = senhaProvisoria
            };
        }

        // ---------------------- LOGIN ----------------------
        public async Task<UsuarioLoginResponseDTO?> LoginUsuarioAsync(UsuarioLoginDTO usuarioLoginDTO)
        {
            var usuario = await _usuarioRepository.BuscarPorEmailAsync(usuarioLoginDTO.Email);
            if (usuario == null)
                return null;

            // Verifica bloqueio
            if (usuario.BloqueadoAte.HasValue && usuario.BloqueadoAte > DateTime.UtcNow)
            {
                var tz = TimeZoneInfo.FindSystemTimeZoneById(
#if WINDOWS
                    "E. South America Standard Time"
#else
                    "America/Sao_Paulo"
#endif
                );
                var horario = TimeZoneInfo.ConvertTimeFromUtc(usuario.BloqueadoAte.Value, tz);
                throw new InvalidOperationException($"Usuário bloqueado até {horario:HH:mm}. Tente novamente mais tarde.");
            }

            // Verifica senha
            bool senhaValida = BCrypt.Net.BCrypt.Verify(usuarioLoginDTO.Senha, usuario.SenhaHash);
            if (!senhaValida)
            {
                usuario.TentativasLogin++;
                await _usuarioRepository.AtualizarUsuarioAsync(usuario);

                if (usuario.TentativasLogin >= 3)
                {
                    usuario.BloqueadoAte = DateTime.UtcNow.AddMinutes(1);
                    usuario.TentativasLogin = 0;
                    await _usuarioRepository.AtualizarUsuarioAsync(usuario);
                }

                return null;
            }

            usuario.TentativasLogin = 0;
            usuario.BloqueadoAte = null;
            await _usuarioRepository.AtualizarUsuarioAsync(usuario);

            string token = GerarToken(usuario);

            return new UsuarioLoginResponseDTO
            {
                Token = token,
                Nome = usuario.Nome,
                Perfil = (int)usuario.Perfil,
                SenhaProvisoria = usuario.SenhaProvisoria,
                DadosConfirmados = usuario.DadosConfirmados
            };
        }

        // ---------------------- ATUALIZAÇÕES ----------------------
        public async Task<bool> AtualizarUsuarioAsync(Guid id, UsuarioUpdateDTO dto)
        {
            var usuario = await _usuarioRepository.BuscarPorIdAsync(id);
            if (usuario == null)
                return false;

            usuario.Nome = dto.Nome;
            usuario.Email = dto.Email;
            usuario.Perfil = (PerfilUsuario)dto.Perfil;
            usuario.Ativo = dto.Ativo;

            await _usuarioRepository.AtualizarUsuarioAsync(usuario);
            return true;
        }

        public async Task<Usuario?> AtualizarPrimeiroAcessoAsync(Guid id, UsuarioUpdatePrimeiroAcessoDTO dto)
        {
            var usuario = await _usuarioRepository.BuscarPorIdAsync(id);
            if (usuario == null) return null;

            var outroComMesmoEmail = await _usuarioRepository.BuscarPorEmailAsync(dto.Email);
            if (outroComMesmoEmail != null && outroComMesmoEmail.Id != usuario.Id)
                return null;

            if (dto.Senha != dto.ConfSenha)
                return null;

            usuario.Nome = dto.Nome;
            usuario.Email = dto.Email;
            usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha);
            usuario.SenhaProvisoria = false;
            usuario.DadosConfirmados = true;

            await _usuarioRepository.AtualizarUsuarioAsync(usuario);
            return usuario;
        }

        // ---------------------- TOKEN ----------------------
        public string GerarToken(Usuario usuario)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(
                _configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key não configurada")
            );

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim("name", usuario.Nome),
                new Claim(ClaimTypes.Role, ((int)usuario.Perfil).ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(3),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        // ---------------------- SENHA PROVISÓRIA ----------------------
        private string GerarSenhaProvisoria()
        {
            const string maiusculas = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string minusculas = "abcdefghijklmnopqrstuvwxyz";
            const string numeros = "0123456789";
            const string especiais = "!@#$%^&*";

            var random = new Random();
            var senha = new List<char>
            {
                maiusculas[random.Next(maiusculas.Length)],
                minusculas[random.Next(minusculas.Length)],
                numeros[random.Next(numeros.Length)],
                especiais[random.Next(especiais.Length)]
            };

            string todos = maiusculas + minusculas + numeros + especiais;
            for (int i = senha.Count; i < 8; i++)
                senha.Add(todos[random.Next(todos.Length)]);

            return new string(senha.OrderBy(_ => random.Next()).ToArray());
        }

        // ---------------------- AUXILIARES ----------------------
        public async Task<Usuario?> ObterUsuarioPorEmailAsync(string email)
            => await _usuarioRepository.BuscarPorEmailAsync(email);

        public async Task<Usuario?> ObterUsuarioPorIdAsync(Guid id)
            => await _usuarioRepository.BuscarPorIdAsync(id);

        //public async Task<IEnumerable<UsuarioTableDTO>> ListarPaginadoAsync(int pagina, int quantidade, Guid? usuarioLogadoId = null)
        //    => await _usuarioRepository.ObterPaginadoAsync(pagina, quantidade, usuarioLogadoId);

        public async Task<IEnumerable<UsuarioTableDTO>> ListarPaginadoAsync(int pagina, int quantidade, Guid? usuarioLogadoId = null, int? perfilLogado = null)
        {
            return await _usuarioRepository.ObterPaginadoAsync(pagina, quantidade, usuarioLogadoId, perfilLogado);
        }

        //public async Task<IEnumerable<UsuarioTableDTO>> ListarDesativadosAsync(int pagina, int quantidade)
        //    => await _usuarioRepository.ObterDesativadosPaginadoAsync(pagina, quantidade);

        public async Task<IEnumerable<UsuarioTableDTO>> ListarDesativadosAsync(int pagina, int quantidade, Guid? usuarioLogadoId = null, int? perfilLogado = null)
        {
            return await _usuarioRepository.ObterDesativadosPaginadoAsync(pagina, quantidade, usuarioLogadoId, perfilLogado);
        }

        public async Task AtivarOuDesativarAsync(Guid id)
        {
            var usuario = await _usuarioRepository.BuscarPorIdAsync(id);
            if (usuario != null)
            {
                usuario.Ativo = !usuario.Ativo;
                await _usuarioRepository.AtualizarUsuarioAsync(usuario);
            }
        }

        public async Task<IEnumerable<UsuarioTableDTO>> ListarTodosAsync(Guid? usuarioLogadoId = null, int? perfilLogado = null)
            => await _usuarioRepository.ListarTodosAsync(usuarioLogadoId, perfilLogado);

        public async Task<IEnumerable<UsuarioTableDTO>> VerificarSemelhantesAsync(string nome, string email, int perfil)
        {
            if (!Enum.IsDefined(typeof(PerfilUsuario), perfil))
            {
                return Enumerable.Empty<UsuarioTableDTO>();
            }

            var perfilEnum = (PerfilUsuario)perfil;
            return await _usuarioRepository.VerificarSemelhantesAsync(nome, email, perfilEnum);
        }
    }
}