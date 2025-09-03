using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Albertus.Domain.Interfaces;
using Albertus.Domain.Models;
using Albertus.Infrastructure.Data;
using Albertus.Domain.DTOs;

namespace Albertus.Infrastructure.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly AppDbContext _context;

        public ClienteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Cliente cliente)
        {
            await _context.Cliente.AddAsync(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task<Cliente> ObterPorIdAsync(int id)
        {
            return await _context.Cliente.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<ClienteTableDTO>> ObterPaginadoAsync(int pagina, int quantidade)
        {
            return await _context.Cliente
                .AsNoTracking()
                .OrderByDescending(c => c.Id)
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .Select(c => new ClienteTableDTO
                {
                    Id = c.Id,
                    Nome = c.Nome,
                    Telefone = c.Telefone,
                    Ativo = c.Ativo
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<ClienteTableDTO>> ObterDesativadosPaginadoAsync(int pagina, int quantidade)
        {
            return await _context.Cliente
                .AsNoTracking()
                .Where(c => !c.Ativo)
                .OrderByDescending(c => c.Id) // <-- Adiciona ordenação para usar índice
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .Select(c => new ClienteTableDTO
                {
                    Id = c.Id,
                    Nome = c.Nome,
                    Telefone = c.Telefone,
                    Ativo = c.Ativo
                })
                .ToListAsync();
        }

        public async Task AtualizarAsync(Cliente cliente)
        {
            _context.Cliente.Update(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ClienteTableDTO>> ListarTodosAsync()
        {
            return await _context.Cliente
                .AsNoTracking()
                .Where(c => c.Ativo)
                .OrderBy(c => c.Nome)
                .Select(c => new ClienteTableDTO
                {
                    Id = c.Id,
                    Nome = c.Nome
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<ClienteTableDTO>> VerificarSemelhantesAsync(string nome, string telefone)
        {
            return await _context.Cliente
                .AsNoTracking()
                .Where(c =>
                    c.Nome.ToLower().Contains(nome.ToLower()) ||
                    c.Telefone == telefone)
                .Select(c => new ClienteTableDTO
                {
                    Id = c.Id,
                    Nome = c.Nome,
                    Telefone = c.Telefone,
                    Ativo = c.Ativo
                })
                .ToListAsync();
        }
    }
}