using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace VestPro.WPF.Services;

public interface INavigationService
{
    ObservableObject? CurrentViewModel { get; }
    event Action? CurrentViewModelChanged;
    void NavigateTo<TViewModel>() where TViewModel : ObservableObject;
    Task NavigateToAsync<TViewModel>() where TViewModel : ObservableObject;
}