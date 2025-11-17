using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Albertus.Domain.DTOs;
using Albertus.Domain.Interfaces;
using Albertus.Domain.Models;
using Albertus.Infrastructure.Data;

namespace Albertus.Infrastructure.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AppDbContext _context;

        public ProdutoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Produto produto)
        {
            await _context.Produto.AddAsync(produto);
            await _context.SaveChangesAsync();
        }

        public async Task<Produto> ObterPorIdAsync(int id)
        {
            return await _context.Produto
                .Include(p => p.Fornecedor)
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<ProdutoTableDTO>> ObterPaginadoAsync(int pagina, int quantidade)
        {
            return await _context.Produto
                .Include(p => p.Fornecedor) //Incluir a navegação
                .Include(p => p.Categoria)
                .AsNoTracking()
                .OrderByDescending(p => p.Id)
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .Select(p => new ProdutoTableDTO
                {
                    Id = p.Id,
                    Nome = p.Nome,
                    PrecoVenda = p.PrecoVenda,
                    Estoque = p.Estoque,
                    NomeFornecedor = p.Fornecedor.Empresa,
                    NomeCategoria = p.Categoria != null ? p.Categoria.Nome : "Sem categoria",
                    Imagem = p.Imagem,
                    Ativo = p.Ativo
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<ProdutoTableDTO>> ObterDesativadosPaginadoAsync(int pagina, int quantidade)
        {
            return await _context.Produto
                .Include(p => p.Fornecedor) //Incluir a navegação
                .Include(p => p.Categoria)
                .AsNoTracking()
                .Where(p => !p.Ativo)
                .OrderByDescending(p => p.Id)
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .Select(p => new ProdutoTableDTO
                {
                    Id = p.Id,
                    Nome = p.Nome,
                    PrecoVenda = p.PrecoVenda,
                    Estoque = p.Estoque,
                    NomeFornecedor = p.Fornecedor.Empresa,
                    NomeCategoria = p.Categoria != null ? p.Categoria.Nome : "Sem categoria",
                    Imagem = p.Imagem,
                    Ativo = p.Ativo
                })
                .ToListAsync();
        }

        public async Task AtualizarAsync(Produto produto)
        {
            _context.Produto.Update(produto);
            await _context.SaveChangesAsync();
        }

        public async Task<Produto> ObterDetalhadoPorIdAsync(int id)
        {
            return await _context.Produto
                .Include(p => p.Fornecedor)
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<ProdutoTableDTO>> ListarTodosAsync()
        {
            return await _context.Produto
                .Include(p => p.Fornecedor) //Incluir a navegação
                .Include(p => p.Categoria)
                .AsNoTracking()
                .Where(p => p.Ativo)
                .OrderBy(p => p.Nome)
                .Select(p => new ProdutoTableDTO
                {
                    Id = p.Id,
                    //Imagem = p.Imagem,
                    Imagem = string.IsNullOrWhiteSpace(p.Imagem) ? "assets/imgProd.png" : p.Imagem,
                    Nome = p.Nome,
                    PrecoVenda = p.PrecoVenda,
                    Estoque = p.Estoque,
                    NomeFornecedor = p.Fornecedor.Empresa,
                    NomeCategoria = p.Categoria != null ? p.Categoria.Nome : "Sem categoria",
                    Ativo = p.Ativo
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<ProdutoTableDTO>> VerificarSemelhantesAsync(string nome)
        {
            return await _context.Produto
                .AsNoTracking()
                .Where(p =>
                    p.Nome.ToLower().Contains(nome.ToLower()))
                .Select(p => new ProdutoTableDTO
                {
                    Id = p.Id,
                    Nome = p.Nome,
                    Ativo = p.Ativo
                })
                .ToListAsync();
        }

        public async Task<int> ObterTotalAtivosAsync()
        {
            return await _context.Produto.CountAsync(p => p.Ativo);
        }
    }
}