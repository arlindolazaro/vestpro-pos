using VestPro.Domain.Enums;
namespace VestPro.Domain.Filtros;

public class ProdutoFiltro
{
    public string? Termo { get; set; }
    public int? CategoriaId { get; set; }
    public int? MarcaId { get; set; }
    public int? CorId { get; set; }
    public int? TamanhoId { get; set; }
    public decimal? PrecoMin { get; set; }
    public decimal? PrecoMax { get; set; }
    public bool ApenasComEstoque { get; set; }
    public bool ApenasAtivos { get; set; } = true;
    public bool? ApenasEmPromocao { get; set; }
    public TipoProduto? TipoProduto { get; set; }
    public int Pagina { get; set; } = 1;
    public int TamanhoPagina { get; set; } = 15;
}