using VestPro.Domain.Entities;
using VestPro.Domain.Enums;
using VestPro.Domain.Filtros;
using VestPro.Domain.Interfaces;

namespace VestPro.Application.Services;

public class ProdutoService : IProdutoService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public ProdutoService(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<(IEnumerable<Produto> Itens, int Total)> ListarAsync(ProdutoFiltro filtro)
    {
        return await _unitOfWork.Produtos.BuscarPaginadoAsync(filtro);
    }

    public async Task<IEnumerable<Categoria>> ListarCategoriasAsync() => await _unitOfWork.Categorias.GetAllAsync();
    public async Task<IEnumerable<Marca>> ListarMarcasAsync() => await _unitOfWork.Marcas.GetAllAsync();
    public async Task<IEnumerable<Cor>> ListarCoresAsync() => await _unitOfWork.Cores.GetAllAsync();
    public async Task<IEnumerable<Tamanho>> ListarTamanhosAsync() => await _unitOfWork.Tamanhos.GetAllAsync();

    public async Task<Produto> CriarAsync(ProdutoInput input)
    {
        ExigirGestor();
        ValidarInput(input);

        var produto = new Produto
        {
            CodigoAuto = await _unitOfWork.Produtos.GerarProximoCodigoAsync(),
            Nome = input.Nome.Trim(),
            CategoriaId = input.CategoriaId,
            MarcaId = input.MarcaId,
            TipoProduto = input.TipoProduto,
            PrecoCompra = input.PrecoCompra,
            PrecoVenda = input.PrecoVenda,
            EmPromocao = input.EmPromocao,
            PrecoPromocional = input.EmPromocao ? input.PrecoPromocional : null,
            Descricao = input.Descricao,
            FotoPath = input.FotoPath,
            Ativo = true
        };

        foreach (var v in input.Variacoes)
        {
            var variacao = new ProdutoVariacao
            {
                TipoProduto = input.TipoProduto,
                CodigoBarras = string.IsNullOrWhiteSpace(v.CodigoBarras) ? null : v.CodigoBarras.Trim(),
                Quantidade = v.Quantidade,
                EstoqueMinimo = v.EstoqueMinimo
            };

            if (input.TipoProduto == TipoProduto.Vestuario)
            {
                variacao.CorId = v.CorId;
                variacao.TamanhoId = v.TamanhoId;
            }
            else if (input.TipoProduto == TipoProduto.Perfume)
            {
                variacao.VolumeMl = v.VolumeMl;
                variacao.TipoPerfume = v.TipoPerfume;
            }

            produto.Variacoes.Add(variacao);
        }

        await _unitOfWork.Produtos.AddAsync(produto);
        await _unitOfWork.SaveChangesAsync();
        return produto;
    }

    public async Task AtualizarAsync(int id, ProdutoInput input)
    {
        ExigirGestor();

        var produto = await _unitOfWork.Produtos.GetByIdComVariacoesAsync(id)
            ?? throw new InvalidOperationException("Produto não encontrado.");

        ValidarInput(input);

        produto.Nome = input.Nome.Trim();
        produto.CategoriaId = input.CategoriaId;
        produto.MarcaId = input.MarcaId;
        produto.TipoProduto = input.TipoProduto;
        produto.PrecoCompra = input.PrecoCompra;
        produto.PrecoVenda = input.PrecoVenda;
        produto.EmPromocao = input.EmPromocao;
        produto.PrecoPromocional = input.EmPromocao ? input.PrecoPromocional : null;
        produto.Descricao = input.Descricao;
        produto.FotoPath = input.FotoPath;
        produto.DataUltimaAlteracao = DateTime.Now;

        SincronizarVariacoes(produto, input.Variacoes);

        _unitOfWork.Produtos.Update(produto);
        await _unitOfWork.SaveChangesAsync();
    }

    private static void SincronizarVariacoes(Produto produto, List<VariacaoInput> novasVariacoes)
    {
        var idsRecebidos = novasVariacoes.Where(v => v.Id.HasValue).Select(v => v.Id!.Value).ToHashSet();

        var paraRemover = produto.Variacoes.Where(v => !idsRecebidos.Contains(v.Id)).ToList();
        foreach (var v in paraRemover)
            produto.Variacoes.Remove(v);

        foreach (var input in novasVariacoes)
        {
            if (input.Id.HasValue)
            {
                var existente = produto.Variacoes.FirstOrDefault(v => v.Id == input.Id.Value);
                if (existente is null) continue;

                existente.TipoProduto = produto.TipoProduto;
                existente.CodigoBarras = string.IsNullOrWhiteSpace(input.CodigoBarras) ? null : input.CodigoBarras.Trim();
                existente.Quantidade = input.Quantidade;
                existente.EstoqueMinimo = input.EstoqueMinimo;

                if (produto.TipoProduto == TipoProduto.Vestuario)
                {
                    existente.CorId = input.CorId;
                    existente.TamanhoId = input.TamanhoId;
                    existente.VolumeMl = null;
                    existente.TipoPerfume = null;
                }
                else if (produto.TipoProduto == TipoProduto.Perfume)
                {
                    existente.VolumeMl = input.VolumeMl;
                    existente.TipoPerfume = input.TipoPerfume;
                    existente.CorId = null;
                    existente.TamanhoId = null;
                }
            }
            else
            {
                var novaVariacao = new ProdutoVariacao
                {
                    TipoProduto = produto.TipoProduto,
                    CodigoBarras = string.IsNullOrWhiteSpace(input.CodigoBarras) ? null : input.CodigoBarras.Trim(),
                    Quantidade = input.Quantidade,
                    EstoqueMinimo = input.EstoqueMinimo
                };

                if (produto.TipoProduto == TipoProduto.Vestuario)
                {
                    novaVariacao.CorId = input.CorId;
                    novaVariacao.TamanhoId = input.TamanhoId;
                }
                else if (produto.TipoProduto == TipoProduto.Perfume)
                {
                    novaVariacao.VolumeMl = input.VolumeMl;
                    novaVariacao.TipoPerfume = input.TipoPerfume;
                }

                produto.Variacoes.Add(novaVariacao);
            }
        }
    }

    public async Task ExcluirAsync(int id)
    {
        ExigirGestor();

        var produto = await _unitOfWork.Produtos.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Produto não encontrado.");

        var foiVendido = await _unitOfWork.Produtos.ProdutoFoiVendidoAsync(id);

        if (foiVendido)
        {
            produto.Ativo = false;
            produto.DataUltimaAlteracao = DateTime.Now;
            _unitOfWork.Produtos.Update(produto);
        }
        else
        {
            _unitOfWork.Produtos.Remove(produto);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    private void ExigirGestor()
    {
        if (_currentUserService.UsuarioAtual?.Perfil != Perfil.Gestor)
            throw new UnauthorizedAccessException("Apenas o Gestor pode realizar esta operação.");
    }

    private static void ValidarInput(ProdutoInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Nome))
            throw new InvalidOperationException("O nome do produto é obrigatório.");
        if (input.CategoriaId <= 0)
            throw new InvalidOperationException("Selecione uma categoria.");
        if (input.MarcaId <= 0)
            throw new InvalidOperationException("Selecione uma marca.");
        if (input.PrecoVenda <= 0)
            throw new InvalidOperationException("O preço de venda deve ser maior que zero.");
        if (input.PrecoCompra < 0)
            throw new InvalidOperationException("O preço de compra não pode ser negativo.");
        if (input.EmPromocao && (input.PrecoPromocional is null || input.PrecoPromocional <= 0))
            throw new InvalidOperationException("Informe um preço promocional válido.");
        if (input.EmPromocao && input.PrecoPromocional >= input.PrecoVenda)
            throw new InvalidOperationException("O preço promocional deve ser menor que o preço de venda.");
        if (input.Variacoes.Count == 0)
            throw new InvalidOperationException("Adicione pelo menos uma variação.");

        if (input.TipoProduto == TipoProduto.Vestuario)
        {
            var combinacoes = input.Variacoes.Select(v => (v.CorId, v.TamanhoId)).ToList();
            if (combinacoes.Distinct().Count() != combinacoes.Count)
                throw new InvalidOperationException("Não pode haver combinações de cor + tamanho repetidas.");

            foreach (var v in input.Variacoes)
            {
                if (!v.CorId.HasValue || v.CorId <= 0)
                    throw new InvalidOperationException("Selecione uma cor para cada variação.");
                if (!v.TamanhoId.HasValue || v.TamanhoId <= 0)
                    throw new InvalidOperationException("Selecione um tamanho para cada variação.");
            }
        }
        else if (input.TipoProduto == TipoProduto.Perfume)
        {
            var combinacoes = input.Variacoes.Select(v => (v.VolumeMl, v.TipoPerfume)).ToList();
            if (combinacoes.Distinct().Count() != combinacoes.Count)
                throw new InvalidOperationException("Não pode haver combinações de volume + tipo repetidas.");

            foreach (var v in input.Variacoes)
            {
                if (!v.VolumeMl.HasValue || v.VolumeMl <= 0)
                    throw new InvalidOperationException("Informe o volume em ml para cada variação.");
                if (string.IsNullOrWhiteSpace(v.TipoPerfume))
                    throw new InvalidOperationException("Informe o tipo de perfume para cada variação.");
            }
        }
        else
        {
            throw new InvalidOperationException("Tipo de produto inválido.");
        }

        foreach (var v in input.Variacoes)
        {
            if (v.Quantidade < 0)
                throw new InvalidOperationException("A quantidade não pode ser negativa.");
            if (v.EstoqueMinimo < 0)
                throw new InvalidOperationException("O estoque mínimo não pode ser negativo.");
        }
    }
}