using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Threading.Tasks;
using VestPro.Domain.Entities;
using VestPro.WPF.Services;
using VestPro.WPF.Views;
using VestPro.WPF.ViewModels;
using VestPro.WPF.ViewModels.Customers;
using VestPro.WPF.ViewModels.Reports;

namespace VestPro.WPF.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;
    private readonly IServiceProvider _serviceProvider;

    [ObservableProperty]
    private ObservableObject? _currentViewModel;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EhGestor))]
    [NotifyPropertyChangedFor(nameof(IniciaisUsuario))]
    [NotifyPropertyChangedFor(nameof(PerfilTexto))]
    private Usuario _usuarioLogado = null!;

    [ObservableProperty]
    private string _menuActivo = "Dashboard";

    [ObservableProperty]
    private bool _sidebarCollapsed;

    public bool EhGestor => UsuarioLogado?.Perfil == Perfil.Gestor;
    public string IniciaisUsuario => ObterIniciais(UsuarioLogado?.Nome);
    public string PerfilTexto => UsuarioLogado?.Perfil == Perfil.Gestor ? "Gestor" : "Atendente";

    // Propriedades para notificações
    public ObservableCollection<NotificacaoItem> Notificacoes { get; } = new();

    public bool TemNotificacoesNaoLidas => Notificacoes.Count > 0;
    public bool SemNotificacoes => Notificacoes.Count == 0;

    private static string ObterIniciais(string? nome)
    {
        if (string.IsNullOrWhiteSpace(nome)) return "?";
        var partes = nome.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return partes.Length == 1
            ? partes[0][0].ToString().ToUpper()
            : $"{partes[0][0]}{partes[^1][0]}".ToUpper();
    }

    public MainWindowViewModel(INavigationService navigationService, IServiceProvider serviceProvider)
    {
        _navigationService = navigationService;
        _serviceProvider = serviceProvider;
        _navigationService.CurrentViewModelChanged += () => CurrentViewModel = _navigationService.CurrentViewModel;

        // Notifica quando a coleção de notificações mudar
        Notificacoes.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(TemNotificacoesNaoLidas));
            OnPropertyChanged(nameof(SemNotificacoes));
        };
    }

    /// <summary>
    /// Chamado uma única vez, logo após o login. Navega directamente para o
    /// Dashboard, SEM passar pelo comando NavegarDashboardAsync — este último
    /// tem um guard (if MenuActivo == "Dashboard") pensado para evitar recarregar
    /// a mesma tela em cliques repetidos do menu, mas como MenuActivo já nasce
    /// como "Dashboard", esse guard bloqueava a navegação inicial e deixava o
    /// ContentControl sem CurrentViewModel (tela branca até o primeiro clique
    /// no menu, que trocava MenuActivo e destravava o guard).
    /// </summary>
    public Task InicializarAsync(Usuario usuario)
    {
        UsuarioLogado = usuario;
        MenuActivo = "Dashboard";
        _ = _navigationService.NavigateToAsync<DashboardViewModel>();

        // Adiciona uma notificação de exemplo
        AdicionarNotificacao("Bem-vindo!", $"Olá {usuario.Nome}, seja bem-vindo ao VestPro!");

        return Task.CompletedTask;
    }

    /// <summary>
    /// Adiciona uma nova notificação e notifica que a propriedade TemNotificacoesNaoLidas mudou
    /// </summary>
    public void AdicionarNotificacao(string titulo, string descricao)
    {
        Notificacoes.Insert(0, new NotificacaoItem { Titulo = titulo, Descricao = descricao });
    }

    /// <summary>
    /// Marca todas as notificações como lidas (remove da lista)
    /// </summary>
    public void MarcarTodasComoLidas()
    {
        Notificacoes.Clear();
    }

    [RelayCommand]
    private void AlternarSidebar()
    {
        SidebarCollapsed = !SidebarCollapsed;
    }

    [RelayCommand]
    private void VerPerfil()
    {
        var mensagem = $"Utilizador: {UsuarioLogado?.Nome ?? "Utilizador"}\n\nFunção: {PerfilTexto}";
        System.Windows.MessageBox.Show(
            mensagem,
            "Perfil do utilizador",
            System.Windows.MessageBoxButton.OK,
            System.Windows.MessageBoxImage.Information);
    }

    [RelayCommand]
    private async Task NavegarDashboardAsync()
    {
        if (MenuActivo == "Dashboard") return;
        MenuActivo = "Dashboard";
        await _navigationService.NavigateToAsync<DashboardViewModel>();
    }

    [RelayCommand]
    private async Task NavegarCategoriasAsync()
    {
        if (MenuActivo == "Categorias") return;
        MenuActivo = "Categorias";
        await _navigationService.NavigateToAsync<CategoriasViewModel>();
    }

    [RelayCommand]
    private async Task NavegarProdutosAsync()
    {
        if (MenuActivo == "Produtos") return;
        MenuActivo = "Produtos";
        await _navigationService.NavigateToAsync<ProdutosViewModel>();
    }

    [RelayCommand]
    private async Task NavegarClientesAsync()
    {
        if (MenuActivo == "Clientes") return;
        MenuActivo = "Clientes";
        await _navigationService.NavigateToAsync<ClientesViewModel>();
    }

    [RelayCommand]
    private async Task NavegarRelatoriosAsync()
    {
        if (MenuActivo == "Relatórios") return;
        MenuActivo = "Relatórios";
        await _navigationService.NavigateToAsync<RelatoriosViewModel>();
    }

    [RelayCommand]
    private async Task AbrirEmConstrucaoAsync(string nomeModulo)
    {
        MenuActivo = nomeModulo;
        switch (nomeModulo)
        {
            case "Sobre":
                await _navigationService.NavigateToAsync<SobreViewModel>();
                return;
            case "Utilizadores":
                await _navigationService.NavigateToAsync<UtilizadoresViewModel>();
                return;
            case "Clientes":
                await _navigationService.NavigateToAsync<ClientesViewModel>();
                return;
            case "Estoque":
                await _navigationService.NavigateToAsync<EstoqueViewModel>();
                return;
            case "Vendas":
                await _navigationService.NavigateToAsync<VendasViewModel>();
                return;
            case "Backup":
                await _navigationService.NavigateToAsync<BackupViewModel>();
                return;
            case "Configurações":
                await _navigationService.NavigateToAsync<ConfiguracoesViewModel>();
                return;
        }

        System.Windows.MessageBox.Show(
            $"O módulo '{nomeModulo}' será implementado na próxima etapa do sistema.\n\n🔧 Em desenvolvimento...",
            "Em construção", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
    }

    [RelayCommand]
    private void Sair()
    {
        var resultado = System.Windows.MessageBox.Show(
            "Tem certeza que deseja sair do VestPro?",
            "Confirmar saída",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Question);

        if (resultado == System.Windows.MessageBoxResult.Yes)
            System.Windows.Application.Current.Shutdown();
    }
}

/// <summary>
/// Representa um item de notificação no sistema
/// </summary>
public class NotificacaoItem
{
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
}