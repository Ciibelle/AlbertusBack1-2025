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
using Albertus.Domain.Services;

namespace Albertus.Infrastructure.Repositories
{
    public class CompraRepository : ICompraRepository
    {
        private readonly AppDbContext _context;

        public CompraRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Compra compra)
        {
            await _context.Compra.AddAsync(compra);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Compra compra)
        {
            _context.Compra.Update(compra);
            await _context.SaveChangesAsync();
        }

        public async Task ExcluirAsync(Compra compra)
        {
            _context.Compra.Remove(compra);
            await _context.SaveChangesAsync();
        }

        public async Task<Compra> ObterPorIdAsync(int id)
        {
            return await _context.Compra
                .Include(c => c.Itens)
                .ThenInclude(i => i.Produto)
                .Include(c => c.Fornecedor)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Compra> ObterDetalhesAsync(int id)
        {
            return await _context.Compra
                .Include(c => c.Itens)
                .ThenInclude(i => i.Produto)
                .Include(c => c.Fornecedor)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<CompraTableDTO>> ObterPaginadoAsync(int pagina, int quantidade)
        {
            return await _context.Compra
                .Include(c => c.Fornecedor)
                .OrderByDescending(c => c.Id)
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .Select(c => new CompraTableDTO
                {
                    Id = c.Id,
                    NomeFornecedor = c.Fornecedor.Empresa,
                    ValorTotal = c.ValorTotal,
                    DataCompra = c.DataCompra
                })
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> ExcluirProdutoDaCompraAsync(int compraId, int produtoId)
        {
            var item = await _context.CompraProduto
                .FirstOrDefaultAsync(i => i.CompraId == compraId && i.ProdutoId == produtoId);

            if (item == null)
                return false;

            _context.CompraProduto.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Compra>> ListarPaginadoAsync(int pagina, int quantidade)
        {
            return await _context.Compra
                .Include(c => c.Fornecedor)
                .OrderByDescending(c => c.DataCompra)
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .ToListAsync();
        }

        //public async Task<IEnumerable<VerificarCompraDTO>> VerificarSemelhantesAsync(int fornecedorId, DateTime dataCompra, List<int> produtoIds)
        //{
        //    return await _context.Compra
        //        .AsNoTracking()
        //        .Where(c =>
        //            c.FornecedorId == fornecedorId &&
        //            c.DataCompra.Date == dataCompra.Date &&
        //            c.Itens.Any(i => produtoIds.Contains(i.ProdutoId))
        //        )
        //        .Select(c => new VerificarCompraDTO
        //        {
        //            FornecedorId = c.FornecedorId,
        //            DataCompra = c.DataCompra,
        //            ProdutoIds = c.Itens.Select(i => i.ProdutoId).ToList()
        //        })
        //        .ToListAsync();
        //}
    }
}