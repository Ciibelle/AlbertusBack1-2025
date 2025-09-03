using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.Models; // Importa o modelo de domínio "Usuario"

// Define o namespace da interface
namespace Albertus.Domain.Interfaces
{
    // Interface que define o contrato para o repositório de usuários
    public interface IUsuarioRepository
    {
        Task AdicionarAsync(Usuario usuario);
        // Método assíncrono para adicionar um novo usuário no banco de dados

        Task<Usuario> BuscarPorEmailAsync(string email);
        // Método assíncrono para buscar um usuário pelo email (usado no login ou validação)

        Task<Usuario> BuscarPorIdAsync(Guid id);
        // Método assíncrono para buscar um usuário pelo ID (usado para obter perfil ou verificar identidade)

        Task<bool> UsuarioExisteAsync(string email);
        // Método assíncrono para verificar se já existe um usuário com o mesmo email (evita duplicações)

        Task AtualizarUsuarioAsync(Usuario usuario);
    }
}