using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VestPro.Application.Services;
using VestPro.Domain.Entities;

namespace VestPro.WPF.ViewModels;

public partial class CategoriasViewModel : ObservableObject
{
    private readonly ICategoriaService _categoriaService;

    public ObservableCollection<Categoria> Categorias { get; } = new();
    public ICollectionView CategoriasView { get; }

    public int TotalCategorias => Categorias.Count;
    public int TotalVisiveis => CategoriasView.Cast<object>().Count();

    [ObservableProperty]
    private Categoria? _categoriaSelecionada;

    [ObservableProperty]
    private string _nome = string.Empty;

    [ObservableProperty]
    private string? _descricao;

    [ObservableProperty]
    private string _mensagem = string.Empty;

    [ObservableProperty]
    private bool _emEdicao;

    [ObservableProperty]
    private string _tituloFormulario = "Nova Categoria";

    [ObservableProperty]
    private string _textoBusca = string.Empty;

    [ObservableProperty]
    private bool _semResultados;

    [ObservableProperty]
    private bool _estaCarregando;

    public CategoriasViewModel(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;

        CategoriasView = CollectionViewSource.GetDefaultView(Categorias);
        CategoriasView.Filter = FiltrarCategoria;

        _ = CarregarAsync();
    }

    private bool FiltrarCategoria(object obj)
    {
        if (string.IsNullOrWhiteSpace(TextoBusca)) return true;
        if (obj is not Categoria categoria) return false;

        return categoria.Nome.Contains(TextoBusca, StringComparison.OrdinalIgnoreCase)
            || (categoria.Descricao?.Contains(TextoBusca, StringComparison.OrdinalIgnoreCase) ?? false);
    }

    partial void OnTextoBuscaChanged(string value)
    {
        CategoriasView.Refresh();
        SemResultados = !CategoriasView.Cast<object>().Any();
        OnPropertyChanged(nameof(TotalVisiveis));
    }

    private async Task CarregarAsync()
    {
        try
        {
            EstaCarregando = true;
            var lista = await _categoriaService.ListarAsync();

            Categorias.Clear();
            foreach (var c in lista.OrderBy(c => c.Nome))
                Categorias.Add(c);

            CategoriasView.Refresh();
            SemResultados = !CategoriasView.Cast<object>().Any();
            OnPropertyChanged(nameof(TotalCategorias));
            OnPropertyChanged(nameof(TotalVisiveis));
        }
        finally
        {
            EstaCarregando = false;
        }
    }

    [RelayCommand]
    private void Novo()
    {
        CategoriaSelecionada = null;
        Nome = string.Empty;
        Descricao = string.Empty;
        TituloFormulario = "Nova Categoria";
        EmEdicao = true;
        Mensagem = string.Empty;
    }

    [RelayCommand]
    private void Editar(Categoria? categoria)
    {
        if (categoria is null) return;

        CategoriaSelecionada = categoria;
        Nome = categoria.Nome;
        Descricao = categoria.Descricao;
        TituloFormulario = "Editar Categoria";
        EmEdicao = true;
        Mensagem = string.Empty;
    }

    [RelayCommand]
    private async Task SalvarAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Nome))
            {
                Mensagem = "O nome da categoria é obrigatório.";
                return;
            }

            if (CategoriaSelecionada is null)
                await _categoriaService.CriarAsync(Nome, Descricao);
            else
                await _categoriaService.AtualizarAsync(CategoriaSelecionada.Id, Nome, Descricao);

            EmEdicao = false;
            Mensagem = string.Empty;
            await CarregarAsync();
        }
        catch (InvalidOperationException ex)
        {
            Mensagem = ex.Message;
        }
        catch (Exception ex)
        {
            Mensagem = "Ocorreu um erro ao salvar a categoria.";
            MessageBox.Show($"Erro: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    [RelayCommand]
    private void Cancelar()
    {
        EmEdicao = false;
        Mensagem = string.Empty;
    }

    [RelayCommand]
    private async Task ExcluirAsync(Categoria? categoria)
    {
        if (categoria is null) return;

        var resultado = MessageBox.Show(
            $"Confirma a exclusão da categoria '{categoria.Nome}'?",
            "Confirmar exclusão",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (resultado != MessageBoxResult.Yes)
            return;

        try
        {
            await _categoriaService.ExcluirAsync(categoria.Id);
            await CarregarAsync();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Não foi possível excluir", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao excluir: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}