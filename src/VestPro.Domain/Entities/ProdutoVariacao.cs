using VestPro.Domain.Enums;

namespace VestPro.Domain.Entities;

public class ProdutoVariacao
{
    public int Id { get; set; }

    public int ProdutoId { get; set; }
    public Produto? Produto { get; set; }

    public TipoProduto TipoProduto { get; set; }

    public int? CorId { get; set; }
    public Cor? Cor { get; set; }

    public int? TamanhoId { get; set; }
    public Tamanho? Tamanho { get; set; }

    public decimal? VolumeMl { get; set; }
    public string? TipoPerfume { get; set; }

    public string? CodigoBarras { get; set; }
    public int Quantidade { get; set; }
    public int EstoqueMinimo { get; set; }
}