using VestPro.Domain.Enums;

namespace VestPro.Domain.Entities;

public class Marca
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;

    public TipoProduto? TipoProduto { get; set; }
}