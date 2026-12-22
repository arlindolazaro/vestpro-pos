using VestPro.Domain.Enums;

namespace VestPro.Application.Services;

public class ProdutoInput
{
    public string Nome { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public int MarcaId { get; set; }
    public TipoProduto TipoProduto { get; set; }
    public decimal PrecoCompra { get; set; }
    public decimal PrecoVenda { get; set; }
    public bool EmPromocao { get; set; }
    public decimal? PrecoPromocional { get; set; }
    public string? Descricao { get; set; }
    public string? FotoPath { get; set; }
    public List<VariacaoInput> Variacoes { get; set; } = new();
}