using VestPro.Domain.Enums;

namespace VestPro.Domain.Entities;

public class Produto
{
    public int Id { get; set; }
    public string CodigoAuto { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;

    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    public int MarcaId { get; set; }
    public Marca? Marca { get; set; }

    public TipoProduto TipoProduto { get; set; }

    public decimal PrecoCompra { get; set; }
    public decimal PrecoVenda { get; set; }

    public bool EmPromocao { get; set; }
    public decimal? PrecoPromocional { get; set; }

    public string? Descricao { get; set; }
    public string? FotoPath { get; set; }

    public DateTime DataCadastro { get; set; } = DateTime.Now;
    public DateTime? DataUltimaAlteracao { get; set; }

    public bool Ativo { get; set; } = true;

    public ICollection<ProdutoVariacao> Variacoes { get; set; } = new List<ProdutoVariacao>();
}