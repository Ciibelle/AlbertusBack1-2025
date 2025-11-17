using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Albertus.Domain.Interfaces;
using Albertus.Domain.Models;
using Albertus.Infrastructure.Data;

namespace Albertus.Infrastructure.Repositories
{
    public class MarcaRepository : IMarcaRepository
    {
        private readonly AppDbContext _context;

        public MarcaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Marca>> ListarTodasAsync()
        {
            return await _context.Marca
                .AsNoTracking()
                .OrderBy(m => m.Nome)
                .ToListAsync();
        }

        public async Task<Marca> ObterPorIdAsync(int id)
        {
            return await _context.Marca.FindAsync(id);
        }

        public async Task AdicionarAsync(Marca marca)
        {
            await _context.Marca.AddAsync(marca);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Marca marca)
        {
            _context.Marca.Update(marca);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(Marca marca)
        {
            _context.Marca.Remove(marca);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> TemFornecedorVinculadoAsync(int marcaId)
        {
            return await _context.Fornecedor
                .AnyAsync(f => f.Marcas.Any(m => m.Id == marcaId));
        }

        public void Anexar(Marca marca)
        {
            _context.Attach(marca);
        }
    }
}