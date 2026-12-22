using Microsoft.EntityFrameworkCore;
using Moq;
using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;
using VestPro.Infrastructure.Data;
using VestPro.WPF.Services;
using VestPro.WPF.ViewModels;

namespace VestPro.Tests;

public class VendaDialogViewModelTests
{
    private static IDbContextFactory<VestProDbContext> CriarDbContextFactoryEmMemoria()
    {
        var options = new DbContextOptionsBuilder<VestProDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var factory = new Mock<IDbContextFactory<VestProDbContext>>();
        factory.Setup(f => f.CreateDbContextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new VestProDbContext(options));

        // Para testes síncronos, também criamos um método síncrono
        factory.Setup(f => f.CreateDbContext())
            .Returns(() => new VestProDbContext(options));

        return factory.Object;
    }

    [Fact]
    public async Task InicializarAsync_deve_preencher_resultados_e_marcar_que_existem_resultados()
    {
        var produto = new Produto
        {
            Id = 1,
            Nome = "Camiseta",
            Ativo = true,
            Variacoes = new List<ProdutoVariacao>
            {
                new() { Id = 10, Quantidade = 5 }
            }
        };

        var produtoRepository = new Mock<IProdutoRepository>();
        produtoRepository
            .Setup(r => r.GetAllComVariacoesAsync())
            .ReturnsAsync(new[] { produto });

        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.SetupGet(u => u.Produtos).Returns(produtoRepository.Object);

        var currentUserService = new Mock<ICurrentUserService>();

        var dbContextFactory = CriarDbContextFactoryEmMemoria();
        var viewModel = new VendaDialogViewModel(
            unitOfWork.Object,
            currentUserService.Object,
            dbContextFactory,
            new ClienteChangeNotifier());

        await viewModel.InicializarAsync();

        Assert.True(viewModel.TemResultadosBusca);
        Assert.Single(viewModel.ResultadosBusca);
    }
}