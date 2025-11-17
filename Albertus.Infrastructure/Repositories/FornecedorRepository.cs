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
            return await _context.Fornecedor
                .Include(f => f.Marcas)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<Fornecedor> ObterPorIdComMarcasAsync(int id)
        {
            return await _context.Fornecedor
                .Include(f => f.Marcas)
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<Fornecedor> ObterPorIdComMarcasParaEdicaoAsync(int id)
        {
            return await _context.Fornecedor
                .Include(f => f.Marcas)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<IEnumerable<Marca>> ObterMarcasPorIdsAsync(List<int> ids)
        {
            return await _context.Marca
                .Where(m => ids.Contains(m.Id))
                .ToListAsync();
        }

        //public async Task AtualizarAsync(Fornecedor fornecedor, List<int>? marcasSelecionadas = null)
        //{
        //    _context.Entry(fornecedor).State = EntityState.Detached;

        //    var fornecedorExistente = await _context.Fornecedor
        //        .Include(f => f.Marcas)
        //        .FirstOrDefaultAsync(f => f.Id == fornecedor.Id);

        //    if (fornecedorExistente == null)
        //        return;

        //    // Atualiza apenas propriedades escalares
        //    fornecedorExistente.Empresa = fornecedor.Empresa;
        //    fornecedorExistente.Representante = fornecedor.Representante;
        //    fornecedorExistente.CEP = fornecedor.CEP;
        //    fornecedorExistente.Endereco = fornecedor.Endereco;
        //    fornecedorExistente.Numero = fornecedor.Numero;
        //    fornecedorExistente.Bairro = fornecedor.Bairro;
        //    fornecedorExistente.Cidade = fornecedor.Cidade;
        //    fornecedorExistente.Estado = fornecedor.Estado;
        //    fornecedorExistente.Email = fornecedor.Email;
        //    fornecedorExistente.Telefone = fornecedor.Telefone;
        //    fornecedorExistente.CNPJ = fornecedor.CNPJ;
        //    fornecedorExistente.Ativo = fornecedor.Ativo;

        //    // Atualiza relação Many-to-Many
        //    fornecedorExistente.Marcas.Clear();

        //    if (marcasSelecionadas != null && marcasSelecionadas.Any())
        //    {
        //        var marcas = await _context.Marca
        //            .Where(m => marcasSelecionadas.Contains(m.Id))
        //            .ToListAsync();

        //        foreach (var marca in marcas)
        //        {
        //            fornecedorExistente.Marcas.Add(marca);
        //        }
        //    }

        //    await _context.SaveChangesAsync();
        //}

        public async Task AtualizarAsync(Fornecedor fornecedor, List<int>? marcasSelecionadas = null)
        {
            // Obter fornecedor rastreado pelo EF
            var fornecedorExistente = await _context.Fornecedor
                .Include(f => f.Marcas)
                .FirstOrDefaultAsync(f => f.Id == fornecedor.Id);

            if (fornecedorExistente == null)
                return;

            // Atualiza apenas propriedades escalares
            fornecedorExistente.Empresa = fornecedor.Empresa;
            fornecedorExistente.Representante = fornecedor.Representante;
            fornecedorExistente.CEP = fornecedor.CEP;
            fornecedorExistente.Endereco = fornecedor.Endereco;
            fornecedorExistente.Numero = fornecedor.Numero;
            fornecedorExistente.Bairro = fornecedor.Bairro;
            fornecedorExistente.Cidade = fornecedor.Cidade;
            fornecedorExistente.Estado = fornecedor.Estado;
            fornecedorExistente.Email = fornecedor.Email;
            fornecedorExistente.Telefone = fornecedor.Telefone;
            fornecedorExistente.CNPJ = fornecedor.CNPJ;
            fornecedorExistente.Ativo = fornecedor.Ativo;

            // Atualiza relação Many-to-Many
            // Remove todas as marcas existentes
            fornecedorExistente.Marcas.Clear();

            if (marcasSelecionadas != null && marcasSelecionadas.Any())
            {
                // Busca as marcas do banco e adiciona à coleção
                var marcas = await _context.Marca
                    .Where(m => marcasSelecionadas.Contains(m.Id))
                    .ToListAsync();

                foreach (var marca in marcas)
                {
                    fornecedorExistente.Marcas.Add(marca);
                }
            }

            // Salva alterações
            await _context.SaveChangesAsync();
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
                .OrderByDescending(f => f.Id) // Adiciona ordenação para usar índice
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

        public async Task<IEnumerable<FornecedorTableDTO>> VerificarSemelhantesAsync(string empresa, string representante, string telefone, string cnpj)
        {
            return await _context.Fornecedor
                .AsNoTracking()
                .Where(f =>
                    (!string.IsNullOrEmpty(empresa) && f.Empresa.ToLower().Contains(empresa.ToLower())) ||
                    (!string.IsNullOrEmpty(representante) && f.Representante.ToLower().Contains(representante.ToLower())) ||
                    (!string.IsNullOrEmpty(telefone) && f.Telefone == telefone) ||
                    (!string.IsNullOrEmpty(cnpj) && f.CNPJ == cnpj))
                .Select(f => new FornecedorTableDTO
                {
                    Id = f.Id,
                    Empresa = f.Empresa,
                    Representante = f.Representante,
                    Telefone = f.Telefone,
                    CNPJ = f.CNPJ,
                    Ativo = f.Ativo
                })
                .ToListAsync();
        }
    }
}