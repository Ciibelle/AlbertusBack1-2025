using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;    // Importa os DTOs usados para transferência de dados
using Albertus.Domain.Models; // Importa o modelo de domínio Usuario

// Define o namespace onde a interface está localizada
namespace Albertus.Domain.Interfaces
{
    // Interface que define o contrato da camada de serviço relacionada ao usuário
    public interface IUsuarioService
    {
        Task<bool> RegistrarUsuarioAsync(UsuarioRegisterDTO usuarioRegisterDTO);
        // Método assíncrono responsável por registrar um novo usuário.
        // Recebe um DTO com os dados de cadastro e retorna true se o cadastro for bem-sucedido.

        Task<LoginResponseDTO> LoginUsuarioAsync(UsuarioLoginDTO usuarioLoginDTO);
        // Método assíncrono que realiza o login do usuário.
        // Recebe um DTO com email e senha e retorna um token JWT se a autenticação for bem-sucedida.

        Task<Usuario?> ObterUsuarioPorEmailAsync(string email);
        // Método assíncrono que retorna um objeto Usuario a partir do email fornecido.
        // Pode ser usado para obter dados do perfil ou validar a existência do usuário.

        Task<bool> AtualizarUsuarioAsync(Guid id, UsuarioUpdateDTO dto);

        Task<Usuario?> ObterUsuarioPorIdAsync(Guid id);

        string GerarToken(Usuario usuario);
    }
}