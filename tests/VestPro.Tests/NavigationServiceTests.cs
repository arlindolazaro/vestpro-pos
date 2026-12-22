using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using VestPro.WPF.Services;

namespace VestPro.Tests;

public class NavigationServiceTests
{
    [Fact]
    public async Task NavigateToAsync_ShouldSetCurrentViewModelImmediately()
    {
        var services = new ServiceCollection();
        services.AddSingleton<StubViewModel>();
        using var provider = services.BuildServiceProvider();

        var navigationService = new NavigationService(provider);
        var viewModel = provider.GetRequiredService<StubViewModel>();

        var navigationTask = navigationService.NavigateToAsync<StubViewModel>();

        Assert.NotNull(navigationService.CurrentViewModel);
        Assert.IsType<StubViewModel>(navigationService.CurrentViewModel);
        Assert.True(navigationTask.IsCompleted);

        viewModel.InitializationSignal.SetResult(true);
        await navigationTask;
    }

    private sealed class StubViewModel : ObservableObject, IInicializavelAsync
    {
        public TaskCompletionSource<bool> InitializationSignal { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task InicializarAsync() => InitializationSignal.Task;
    }
}
