using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;
using System.Text.RegularExpressions;
using Albertus.Domain.DTOs;
using Albertus.Domain.Interfaces;
using Albertus.Domain.Models;
using Microsoft.AspNetCore.Http;
using Albertus.Domain.Services;

namespace Albertus.Domain.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _repository;
        private readonly IBlobService _blobService;

        public ProdutoService(IProdutoRepository repository, IBlobService blobService)
        {
            _repository = repository;
            _blobService = blobService;
        }

        public async Task CadastrarAsync(ProdutoRegisterDTO dto, IFormFile? imagem = null)
        {
            string imagemUrl = null;

            if (imagem != null && imagem.Length > 0)
            {
                // Faz upload da imagem para o Azure Blob
                imagemUrl = await _blobService.UploadFileAsync(imagem);
            }

            var produto = new Produto
            {
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                CategoriaId = dto.CategoriaId == 0 ? null : dto.CategoriaId,
                Marca = dto.Marca,
                FornecedorId = dto.FornecedorId,
                PrecoCusto = dto.PrecoCusto,
                PrecoVenda = dto.PrecoVenda,
                Imagem = imagemUrl ?? "assets/imgProd.png",
                Estoque = dto.Estoque,
                Ativo = true
            };

            await _repository.AdicionarAsync(produto);
        }

        public async Task<IEnumerable<ProdutoTableDTO>> ListarPaginadoAsync(int pagina, int quantidade)
        {
            return await _repository.ObterPaginadoAsync(pagina, quantidade);
        }

        public async Task<IEnumerable<ProdutoTableDTO>> ListarDesativadosAsync(int pagina, int quantidade)
        {
            return await _repository.ObterDesativadosPaginadoAsync(pagina, quantidade);
        }

        public async Task<Produto> ObterPorIdAsync(int id)
        {
            return await _repository.ObterPorIdAsync(id);
        }

        public async Task AtivarOuDesativarAsync(int id)
        {
            var produto = await _repository.ObterPorIdAsync(id);
            if (produto != null)
            {
                produto.Ativo = !produto.Ativo;
                await _repository.AtualizarAsync(produto);
            }
        }

        public async Task<bool> AtualizarAsync(int id, ProdutoRegisterDTO dto, IFormFile? imagem = null)
        {
            var produto = await _repository.ObterPorIdAsync(id);

            if (produto == null)
                return false;

            produto.Nome = dto.Nome;
            produto.Descricao = dto.Descricao;
            produto.CategoriaId = dto.CategoriaId == 0 ? null : dto.CategoriaId;
            produto.Marca = dto.Marca;
            produto.FornecedorId = dto.FornecedorId;
            produto.PrecoCusto = dto.PrecoCusto;
            produto.PrecoVenda = dto.PrecoVenda;
            produto.Estoque = dto.Estoque;

            if (imagem != null && imagem.Length > 0)
            {
                // Deleta a antiga, se existir
                if (!string.IsNullOrWhiteSpace(produto.Imagem) &&
                    !produto.Imagem.Contains("assets/imgProd.png"))
                {
                    await _blobService.DeleteFileAsync(produto.Imagem);
                }

                // Cria nome fixo baseado no produtoId
                var nomeArquivo = $"produto-{produto.Id}{Path.GetExtension(imagem.FileName)}";
                produto.Imagem = await _blobService.UploadFileAsync(imagem, nomeArquivo);
            }

            // Se não veio imagem e está null, aplica a padrão
            produto.Imagem ??= "assets/imgProd.png";

            await _repository.AtualizarAsync(produto);
            return true;
        }

        public async Task<string> UploadImagemAsync(IFormFile file)
        {
            if (file == null) return null;

            var url = await _blobService.UploadFileAsync(file);
            return url;
        }

        public async Task<ProdutoDetailsDTO> ObterDetalhadoPorIdAsync(int id)
        {
            var produto = await _repository.ObterDetalhadoPorIdAsync(id);

            if (produto == null) return null;

            return new ProdutoDetailsDTO
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                CategoriaId = produto.CategoriaId ?? 0,
                NomeCategoria = produto.Categoria?.Nome ?? "Sem categoria",
                Marca = produto.Marca,
                PrecoCusto = produto.PrecoCusto,
                PrecoVenda = produto.PrecoVenda,
                Imagem = string.IsNullOrWhiteSpace(produto.Imagem)
                    ? "assets/imgProd.png"
                    : produto.Imagem,
                Estoque = produto.Estoque,
                FornecedorId = produto.FornecedorId,
                NomeFornecedor = produto.Fornecedor?.Empresa ?? "Fornecedor não informado"
            };
        }

        public async Task<IEnumerable<ProdutoTableDTO>> ListarTodosAsync()
        {
            return await _repository.ListarTodosAsync();
        }

        public async Task<IEnumerable<ProdutoTableDTO>> VerificarSemelhantesAsync(string nome)
        {
            return await _repository.VerificarSemelhantesAsync(nome);
        }

        public async Task<int> ObterTotalAtivosAsync()
        {
            return await _repository.ObterTotalAtivosAsync();
        }
    }
}