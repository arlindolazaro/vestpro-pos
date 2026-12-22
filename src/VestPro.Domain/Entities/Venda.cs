namespace VestPro.Domain.Entities;

public class Venda
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public int? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public DateTime DataHora { get; set; } = DateTime.Now;

    public decimal Subtotal { get; set; }
    public decimal Desconto { get; set; }
    public decimal Total { get; set; }
    public decimal ValorRecebido { get; set; }
    public decimal Troco { get; set; }

    public FormaPagamento FormaPagamento { get; set; }
    public StatusVenda Status { get; set; } = StatusVenda.Concluida;

    public ICollection<ItemVenda> Itens { get; set; } = new List<ItemVenda>();
}