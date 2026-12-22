using VestPro.Domain.Entities;
using VestPro.WPF.ViewModels.Customers;

namespace VestPro.Tests;

public class ClientesCrmTests
{
    [Fact]
    public void CalcularResumo_DeveAgruparVendasPorClienteECalcularValores()
    {
        var cliente = new Usuario { Id = 11, Nome = "Maria" };
        var vendas = new List<Venda>
        {
            new Venda
            {
                Id = 1,
                UsuarioId = cliente.Id,
                Usuario = cliente,
                DataHora = new DateTime(2026, 6, 1),
                Total = 150m,
                Itens = new List<ItemVenda> { new ItemVenda { Quantidade = 2, Subtotal = 150m } }
            },
            new Venda
            {
                Id = 2,
                UsuarioId = cliente.Id,
                Usuario = cliente,
                DataHora = new DateTime(2026, 6, 10),
                Total = 220m,
                Itens = new List<ItemVenda> { new ItemVenda { Quantidade = 1, Subtotal = 220m } }
            }
        };

        var resultado = ClienteCrmSummaryCalculator.Build(vendas);

        Assert.Single(resultado);
        var resumo = resultado[0];
        Assert.Equal("Maria", resumo.Nome);
        Assert.Equal(2, resumo.Compras);
        Assert.Equal(370m, resumo.TotalGasto);
        Assert.Equal(3, resumo.QuantidadeItens);
        Assert.True(resumo.EhRecorrente);
    }

    [Fact]
    public void ValidarCliente_DeveAceitarTelefoneComNumerosValidos()
    {
        var erro = ClienteRegistrationValidator.Validate("João António", "+258", "846123456", false);

        Assert.Null(erro);
    }

    [Fact]
    public void ValidarCliente_DeveRejeitarNomeMuitoCurto()
    {
        var erro = ClienteRegistrationValidator.Validate("A", "+258", "846123456", false);

        Assert.Equal("O nome completo deve ter pelo menos 2 caracteres.", erro);
    }
}
