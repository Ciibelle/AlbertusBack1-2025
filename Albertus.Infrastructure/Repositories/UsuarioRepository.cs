using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.Models;           // Importa o modelo de domínio que representa a entidade Usuario
using Albertus.Infrastructure.Data;     // Importa o contexto do banco de dados
using Albertus.Domain.Interfaces;       // Importa a interface que define os métodos que o repositório deve implementar
using Microsoft.EntityFrameworkCore;    // Importa o EF Core para realizar operações assíncronas com o banco de dados

namespace Albertus.Infrastructure.Repositories
{
    // Implementação da interface IUsuarioRepository, responsável por interagir com o banco de dados
    public class UsuarioRepository : IUsuarioRepository
    {
        // Instância do contexto de banco de dados (injeção de dependência)
        private readonly AppDbContext _context;

        // Construtor que recebe o contexto via injeção de dependência
        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        // Busca um usuário pelo email, retorna o primeiro que encontrar ou null
        public async Task<Usuario> BuscarPorEmailAsync(string email)
        {
            return await _context.Usuario.FirstOrDefaultAsync(u => u.email == email);
        }

        // Busca um usuário pelo ID (Guid), retorna o primeiro que encontrar ou null
        public async Task<Usuario> BuscarPorIdAsync(Guid id)
        {
            return await _context.Usuario.FirstOrDefaultAsync(u => u.Id == id);
        }

        // Adiciona um novo usuário no banco e salva as alterações
        public async Task AdicionarAsync(Usuario usuario)
        {
            _context.Usuario.Add(usuario); // Adiciona à tabela
            await _context.SaveChangesAsync(); // Salva mudanças no banco
        }

        // Verifica se já existe um usuário com o email informado
        public async Task<bool> UsuarioExisteAsync(string email)
        {
            return await _context.Usuario.AnyAsync(u => u.email == email);
        }
        ///////////////
        public async Task AtualizarUsuarioAsync(Usuario usuario)
        {
            _context.Usuario.Update(usuario);
            await _context.SaveChangesAsync();
        }
        ///////////////
    }
}