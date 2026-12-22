using VestPro.Domain.Enums;

namespace VestPro.Application.Services;

public class VariacaoInput
{
    public int? Id { get; set; }
    public TipoProduto TipoProduto { get; set; }
    public int? CorId { get; set; }
    public int? TamanhoId { get; set; }
    public decimal? VolumeMl { get; set; }
    public string? TipoPerfume { get; set; }
    public string? CodigoBarras { get; set; }
    public int Quantidade { get; set; }
    public int EstoqueMinimo { get; set; }
}