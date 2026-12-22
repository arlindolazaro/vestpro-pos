using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;

using System;
using System.Threading.Tasks;

namespace VestPro.WPF.Services;

public class NavigationService : INavigationService
{
    private readonly IServiceProvider _rootProvider;
    private IServiceScope? _currentScope;
    private ObservableObject? _currentViewModel;

    public ObservableObject? CurrentViewModel
    {
        get => _currentViewModel;
        private set
        {
            _currentViewModel = value;
            CurrentViewModelChanged?.Invoke();
        }
    }

    public event Action? CurrentViewModelChanged;

    public NavigationService(IServiceProvider rootProvider)
    {
        _rootProvider = rootProvider;
    }

    public Task NavigateToAsync<TViewModel>() where TViewModel : ObservableObject
    {
        if (CurrentViewModel is IDisposable disposableVm)
            disposableVm.Dispose();

        _currentScope?.Dispose();
        _currentScope = _rootProvider.CreateScope();

        var viewModel = _currentScope.ServiceProvider.GetRequiredService<TViewModel>();
        CurrentViewModel = viewModel;

        if (viewModel is IInicializavelAsync inicializavel)
            _ = InicializarViewModelAsync(inicializavel);

        return Task.CompletedTask;
    }

    private async Task InicializarViewModelAsync(IInicializavelAsync inicializavel)
    {
        try
        {
            await inicializavel.InicializarAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    // Manter para compatibilidade com chamadas síncronas
    public void NavigateTo<TViewModel>() where TViewModel : ObservableObject
    {
        _ = NavigateToAsync<TViewModel>();
    }
}