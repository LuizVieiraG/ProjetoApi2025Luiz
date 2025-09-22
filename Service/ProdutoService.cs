using AutoMapper;
using Dominio.Dtos;
using Dominio.Entidades;
using Interface.Repositorio;
using Interface.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepositorio _repositorio;
        private readonly IMapper _mapper;

        public ProdutoService(IProdutoRepositorio repositorio, IMapper mapper)
        {
            _repositorio = repositorio;
            _mapper = mapper;
        }

        public async Task<ProdutoDto> addAsync(ProdutoDto produtoDto)
        {
            var produto = _mapper.Map<Produto>(produtoDto);
            var produtoAdicionado = await _repositorio.addAsync(produto);
            return _mapper.Map<ProdutoDto>(produtoAdicionado);
        }

        public async Task<ProdutoDto?> getAsync(int id)
        {
            var produto = await _repositorio.getAsync(id);
            return produto != null ? _mapper.Map<ProdutoDto>(produto) : null;
        }

        public async Task<IEnumerable<ProdutoDto>> getAllAsync(Func<ProdutoDto, bool> filtro)
        {
            var produtos = await _repositorio.getAllAsync(p => true);
            var produtosDto = _mapper.Map<IEnumerable<ProdutoDto>>(produtos);
            return produtosDto.Where(filtro);
        }

        public async Task<IEnumerable<ProdutoDto>> getByCategoriaAsync(int idCategoria)
        {
            var produtos = await _repositorio.getByCategoriaAsync(idCategoria);
            return _mapper.Map<IEnumerable<ProdutoDto>>(produtos);
        }

        public async Task<IEnumerable<ProdutoDto>> getByMarcaAsync(string marca)
        {
            var produtos = await _repositorio.getByMarcaAsync(marca);
            return _mapper.Map<IEnumerable<ProdutoDto>>(produtos);
        }

        public async Task<IEnumerable<ProdutoDto>> getProdutosEmEstoqueAsync()
        {
            var produtos = await _repositorio.getProdutosEmEstoqueAsync();
            return _mapper.Map<IEnumerable<ProdutoDto>>(produtos);
        }

        public async Task<bool> atualizarEstoqueAsync(int idProduto, int quantidade)
        {
            return await _repositorio.atualizarEstoqueAsync(idProduto, quantidade);
        }

        public async Task<IEnumerable<ProdutoDto>> buscarProdutosAsync(string termo)
        {
            var produtos = await _repositorio.getAllAsync(p => 
                p.Nome.Contains(termo) || 
                p.Descricao.Contains(termo) || 
                p.Marca.Contains(termo) || 
                p.Modelo.Contains(termo));
            return _mapper.Map<IEnumerable<ProdutoDto>>(produtos);
        }

        public async Task removeAsync(int id)
        {
            var produto = await _repositorio.getAsync(id);
            if (produto != null)
            {
                await _repositorio.removeAsync(produto);
            }
        }

        public async Task<ProdutoDto> updateAsync(ProdutoDto produtoDto)
        {
            var produto = _mapper.Map<Produto>(produtoDto);
            await _repositorio.updateAsync(produto);
            return produtoDto;
        }
    }
}

