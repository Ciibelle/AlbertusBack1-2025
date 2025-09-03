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
    public class FornecedorRepository : IFornecedorRepository
    {
        private readonly AppDbContext _context;

        public FornecedorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Fornecedor fornecedor)
        {
            await _context.Fornecedor.AddAsync(fornecedor);
            await _context.SaveChangesAsync();
        }

        public async Task<Fornecedor> ObterPorIdAsync(int id)
        {
            return await _context.Fornecedor.FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<IEnumerable<FornecedorTableDTO>> ObterPaginadoAsync(int pagina, int quantidade)
        {
            return await _context.Fornecedor
                .AsNoTracking()
                .OrderByDescending(f => f.Id)
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .Select(f => new FornecedorTableDTO
                {
                    Id = f.Id,
                    Empresa = f.Empresa,
                    Representante = f.Representante,
                    Telefone = f.Telefone,
                    Ativo = f.Ativo
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<FornecedorTableDTO>> ObterDesativadosPaginadoAsync(int pagina, int quantidade)
        {
            return await _context.Fornecedor
                .AsNoTracking()
                .Where(f => !f.Ativo)
                .OrderByDescending(f => f.Id) // <-- Adiciona ordenação para usar índice
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .Select(f => new FornecedorTableDTO
                {
                    Id = f.Id,
                    Empresa = f.Empresa,
                    Representante = f.Representante,
                    Telefone = f.Telefone,
                    Ativo = f.Ativo
                })
                .ToListAsync();
        }

        public async Task AtualizarAsync(Fornecedor fornecedor)
        {
            _context.Fornecedor.Update(fornecedor);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<FornecedorTableDTO>> ListarTodosAsync()
        {
            return await _context.Fornecedor
                .AsNoTracking()
                .Where(f => f.Ativo)
                .OrderBy(f => f.Empresa)
                .Select(f => new FornecedorTableDTO
                {
                    Id = f.Id,
                    Empresa = f.Empresa
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<FornecedorTableDTO>> VerificarSemelhantesAsync(string empresa, string representante, string telefone)
        {
            return await _context.Fornecedor
                .AsNoTracking()
                .Where(f =>
                    f.Empresa.ToLower().Contains(empresa.ToLower()) ||
                    f.Representante.ToLower().Contains(representante.ToLower()) ||
                    f.Telefone == telefone)
                .Select(f => new FornecedorTableDTO
                {
                    Id = f.Id,
                    Empresa = f.Empresa,
                    Representante = f.Representante,
                    Telefone = f.Telefone,
                    Ativo = f.Ativo
                })
                .ToListAsync();
        }
    }
}