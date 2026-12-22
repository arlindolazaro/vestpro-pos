namespace VestPro.Domain.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string NomeCompleto { get; set; } = string.Empty;
    public string CodigoPais { get; set; } = "+258";
    public string Telefone { get; set; } = string.Empty;
    public string TelefoneCompleto => $"{CodigoPais} {Telefone}".Trim();
    public int? VendedorId { get; set; }
    public Usuario? Vendedor { get; set; }
    public DateTime DataCadastro { get; set; } = DateTime.Now;
    public string? Observacoes { get; set; }
}
