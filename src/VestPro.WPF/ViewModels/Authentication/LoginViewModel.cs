using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;

namespace VestPro.WPF.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ICurrentUserService _currentUserService;

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _mensagemErro = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    public event Action<Usuario>? LoginSucesso;

    public LoginViewModel(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _currentUserService = currentUserService;
    }

    [RelayCommand]
    private async Task EntrarAsync(object? parametroSenha)
    {
        MensagemErro = string.Empty;

        if (parametroSenha is not PasswordBox passwordBox)
            return;

        var senha = passwordBox.Password;

        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(senha))
        {
            MensagemErro = "Informe o utilizador e a senha.";
            return;
        }

        IsBusy = true;
        try
        {
            var usuario = await _unitOfWork.Usuarios.GetByUsernameAsync(Username);

            // Verifica identidade/senha ANTES de checar o estado da conta,
            // para não revelar a existência de utilizadores a quem não sabe a senha.
            if (usuario is null || !_passwordHasher.Verify(senha, usuario.SenhaHash))
            {
                MensagemErro = "Utilizador ou senha inválidos.";
                return;
            }

            if (!usuario.Ativo)
            {
                MensagemErro = "Esta conta está inactiva.";
                return;
            }

            _currentUserService.DefinirUsuarioAtual(usuario);
            LoginSucesso?.Invoke(usuario);
        }
        finally
        {
            IsBusy = false;
        }
    }
}