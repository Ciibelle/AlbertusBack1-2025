using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Interfaces;
using Albertus.Domain.Models;
using Albertus.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Albertus.Infrastructure.Repositories
{
    public class VendaRepository : IVendaRepository
    {
        private readonly AppDbContext _context;

        public VendaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Venda venda)
        {
            await _context.Venda.AddAsync(venda);
            await _context.SaveChangesAsync();
        }

        //public async Task AtualizarAsync(Venda venda)
        //{
        //    _context.Venda.Update(venda);
        //    await _context.SaveChangesAsync();
        //}

        public async Task ExcluirAsync(Venda venda)
        {
            _context.Venda.Remove(venda);
            await _context.SaveChangesAsync();
        }

        public async Task<Venda> ObterPorIdAsync(int id)
        {
            return await _context.Venda
                .Include(v => v.Itens)
                .ThenInclude(i => i.Produto)
                .Include(v => v.Cliente)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<Venda> ObterDetalhesAsync(int id)
        {
            return await _context.Venda
                .Include(v => v.Itens)
                .ThenInclude(i => i.Produto)
                .Include(v => v.Cliente)
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<IEnumerable<VendaTableDTO>> ObterPaginadoAsync(int pagina, int quantidade)
        {
            return await _context.Venda
                .Include(v => v.Cliente)
                .OrderByDescending(v => v.DataVenda)
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .Select(v => new VendaTableDTO
                {
                    Id = v.Id,
                    NomeCliente = v.Cliente != null ? v.Cliente.Nome : "Cliente não informado",
                    ValorTotal = v.ValorTotal,
                    DataVenda = v.DataVenda,
                    FormaPagamento = v.FormaPagamento,
                    Status = v.Status,
                    IsRecebimento = v.IsRecebimento
                })
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<VendaTableDTO>> ObterVendasAPrazoPorClienteAsync(int clienteId)
        {
            return await _context.Venda
                .Include(v => v.Cliente)
                .Where(v => v.ClienteId == clienteId
                    && v.FormaPagamento == FormaPag.Prazo
                    && v.Status == StatusVenda.Pendente
                    && v.FoiPaga == false)
                .OrderByDescending(v => v.DataVenda)
                .Select(v => new VendaTableDTO
                {
                    Id = v.Id,
                    ClienteId = v.ClienteId ?? 0,
                    NomeCliente = v.Cliente != null ? v.Cliente.Nome : string.Empty,
                    ValorTotal = v.ValorTotal,
                    DataVenda = v.DataVenda,
                    FormaPagamento = v.FormaPagamento,
                    Status = v.Status,
                    IsRecebimento = v.IsRecebimento
                })
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task SalvarAlteracoesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}