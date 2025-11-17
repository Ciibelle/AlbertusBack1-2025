using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Interfaces;
using Albertus.Domain.Models;

namespace Albertus.Domain.Services
{
    public class CompraService : ICompraService
    {
        private readonly ICompraRepository _repository;
        private readonly IProdutoRepository _produtoRepository;

        public CompraService(ICompraRepository repository, IProdutoRepository produtoRepository)
        {
            _repository = repository;
            _produtoRepository = produtoRepository;
        }

        public async Task CadastrarCompraAsync(CompraCreateDTO dto)
        {
            var compra = new Compra
            {
                FornecedorId = dto.FornecedorId,
                DataCompra = dto.DataCompra,
                ValorTotal = dto.Itens.Sum(i => i.ValorUnitario * i.Quantidade)
            };

            foreach (var item in dto.Itens)
            {
                compra.Itens.Add(new CompraProduto
                {
                    ProdutoId = item.ProdutoId,
                    Quantidade = item.Quantidade,
                    ValorUnitario = item.ValorUnitario
                });
            }

            await _repository.AdicionarAsync(compra);
        }

        public async Task<IEnumerable<CompraTableDTO>> ListarComprasAsync(int pagina, int quantidade)
        {
            return await _repository.ObterPaginadoAsync(pagina, quantidade);
        }

        public async Task<CompraDetailsDTO> ObterDetalhesAsync(int id)
        {
            var compra = await _repository.ObterDetalhesAsync(id);
            if (compra == null) return null;

            return new CompraDetailsDTO
            {
                Id = compra.Id,
                FornecedorId = compra.FornecedorId,
                NomeFornecedor = compra.Fornecedor?.Empresa ?? "Fornecedor não informado",
                DataCompra = compra.DataCompra,
                ValorTotal = compra.ValorTotal,
                Itens = compra.Itens.Select(i => new CompraProdutoDTO
                {
                    ProdutoId = i.ProdutoId,
                    NomeProduto = i.Produto?.Nome,
                    Quantidade = i.Quantidade,
                    ValorUnitario = i.ValorUnitario
                }).ToList()
            };
        }

        public async Task<bool> AtualizarCompraAsync(int id, CompraUpdateDTO dto)
        {
            var compra = await _repository.ObterPorIdAsync(id);
            if (compra == null)
                return false;

            compra.DataCompra = dto.DataCompra;
            compra.ValorTotal = dto.Itens.Sum(i => i.ValorUnitario * i.Quantidade);

            compra.Itens.Clear();
            foreach (var item in dto.Itens)
            {
                compra.Itens.Add(new CompraProduto
                {
                    ProdutoId = item.ProdutoId,
                    Quantidade = item.Quantidade,
                    ValorUnitario = item.ValorUnitario
                });
            }

            await _repository.AtualizarAsync(compra);
            return true;
        }

        public async Task<bool> ConfirmarRecebimentoAsync(int id)
        {
            var compra = await _repository.ObterDetalhesAsync(id);
            if (compra == null) return false;

            foreach (var item in compra.Itens)
            {
                var produto = await _produtoRepository.ObterPorIdAsync(item.ProdutoId);
                if (produto != null)
                {
                    produto.Estoque += item.Quantidade;
                    await _produtoRepository.AtualizarAsync(produto);
                }
            }

            return true;
        }

        public async Task<bool> ExcluirCompraAsync(int id)
        {
            var compra = await _repository.ObterPorIdAsync(id);
            if (compra == null)
                return false;

            await _repository.ExcluirAsync(compra);
            return true;
        }

        public async Task<bool> ExcluirProdutoDaCompraAsync(int compraId, int produtoId)
        {
            return await _repository.ExcluirProdutoDaCompraAsync(compraId, produtoId);
        }

        public async Task<IEnumerable<CompraTableDTO>> ListarPaginadoAsync(int pagina, int quantidade)
        {
            var compras = await _repository.ListarPaginadoAsync(pagina, quantidade);

            return compras.Select(c => new CompraTableDTO
            {
                Id = c.Id,
                NomeFornecedor = c.Fornecedor.Empresa,
                ValorTotal = c.ValorTotal,
                DataCompra = c.DataCompra
            });
        }

        //public async Task<IEnumerable<VerificarCompraDTO>> VerificarSemelhantesAsync(int fornecedorId, DateTime dataCompra, List<int> produtoIds)
        //{
        //    return await _repository.VerificarSemelhantesAsync(fornecedorId, dataCompra, produtoIds);
        //}
    }
}