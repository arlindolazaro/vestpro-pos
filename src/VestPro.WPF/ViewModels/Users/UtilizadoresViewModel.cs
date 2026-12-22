using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;
using VestPro.WPF.Services;
using VestPro.WPF.Views;

namespace VestPro.WPF.ViewModels;

public partial class UtilizadoresViewModel : ObservableObject, IInicializavelAsync
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _hasher;

    // Contador de sequência: só o resultado da chamada mais recente
    // pode actualizar a lista. Respostas de chamadas antigas (que
    // chegam atrasadas) são descartadas.
    private int _sequenciaCarregamento;

    public ObservableCollection<Usuario> Utilizadores { get; } = new();

    [ObservableProperty] private string _pesquisa = string.Empty;
    [ObservableProperty] private string _perfilFiltro = "Todos";
    [ObservableProperty] private bool _mostrarInativos;
    [ObservableProperty] private bool _carregando;

    public List<string> PerfisFiltroDisponiveis { get; } = new() { "Todos", "Gestor", "Atendente" };

    public bool SemResultados => !Carregando && Utilizadores.Count == 0;

    public UtilizadoresViewModel(IUnitOfWork uow, IPasswordHasher hasher)
    {
        _uow = uow;
        _hasher = hasher;
    }

    public async Task InicializarAsync() => await CarregarAsync();

    private async Task CarregarAsync()
    {
        var minhaSequencia = ++_sequenciaCarregamento;
        Carregando = true;
        try
        {
            var lista = (await _uow.Usuarios.GetAllAsync())
                .Where(u => string.IsNullOrWhiteSpace(Pesquisa) ||
                            u.Nome.Contains(Pesquisa, StringComparison.OrdinalIgnoreCase) ||
                            u.Username.Contains(Pesquisa, StringComparison.OrdinalIgnoreCase))
                .Where(u => PerfilFiltro == "Todos" || u.Perfil.ToString() == PerfilFiltro)
                .Where(u => MostrarInativos || u.Ativo)
                .OrderBy(u => u.Nome)
                .ToList();

            // Se, enquanto esperávamos o banco, uma chamada mais nova já foi
            // disparada (outra tecla digitada, outro filtro alterado), esta
            // resposta está desactualizada — não mexe na lista.
            if (minhaSequencia != _sequenciaCarregamento)
                return;

            Utilizadores.Clear();
            foreach (var u in lista) Utilizadores.Add(u);
        }
        finally
        {
            if (minhaSequencia == _sequenciaCarregamento)
            {
                Carregando = false;
                OnPropertyChanged(nameof(SemResultados));
            }
        }
    }

    partial void OnPesquisaChanged(string value) => _ = CarregarAsync();
    partial void OnPerfilFiltroChanged(string value) => _ = CarregarAsync();
    partial void OnMostrarInativosChanged(bool value) => _ = CarregarAsync();

    [RelayCommand]
    private async Task NovoUtilizadorAsync() => await AbrirDialogAsync(null);

    [RelayCommand]
    private async Task EditarUtilizadorAsync(Usuario u) => await AbrirDialogAsync(u);

    private async Task AbrirDialogAsync(Usuario? paraEditar)
    {
        var dialogVm = new UtilizadorDialogViewModel(_uow, _hasher);
        await dialogVm.InicializarAsync(paraEditar);

        var owner = System.Windows.Application.Current.Windows
            .OfType<Window>()
            .FirstOrDefault(w => w.IsActive && !(w is UtilizadorDialog))
            ?? System.Windows.Application.Current.Windows
            .OfType<Window>()
            .FirstOrDefault(w => w.IsVisible && !(w is UtilizadorDialog));

        var dialog = new UtilizadorDialog(dialogVm);

        if (owner != null && !ReferenceEquals(owner, dialog))
            dialog.Owner = owner;

        dialog.ShowDialog();

        if (dialogVm.Confirmado)
            await CarregarAsync();
    }

    [RelayCommand]
    private async Task ToggleAtivoAsync(Usuario u)
    {
        u.Ativo = !u.Ativo;
        _uow.Usuarios.Update(u);
        await _uow.SaveChangesAsync();
        await CarregarAsync();
    }
}