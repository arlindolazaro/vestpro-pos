using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;

namespace VestPro.WPF.ViewModels;

public partial class UtilizadorDialogViewModel : ObservableObject
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _hasher;

    public bool EhEdicao { get; private set; }
    public int? UtilizadorId { get; private set; }
    public string Titulo => EhEdicao ? "Editar Utilizador" : "Novo Utilizador";
    public string DataRegistoExibicao { get; private set; } = "Novo registo";

    [ObservableProperty] private string _nome = string.Empty;
    [ObservableProperty] private string _username = string.Empty;
    [ObservableProperty] private string _senha = string.Empty;
    [ObservableProperty] private string _confirmarSenha = string.Empty;
    [ObservableProperty] private Perfil _perfilSelecionado = Perfil.Atendente;
    [ObservableProperty] private bool _ativo = true;
    [ObservableProperty] private string? _erroGeral;

    public List<Perfil> PerfisDisponiveis { get; } = new() { Perfil.Gestor, Perfil.Atendente };

    public string Iniciais => string.IsNullOrWhiteSpace(Nome) ? "?" : Nome.Trim()[0].ToString().ToUpper();
    partial void OnNomeChanged(string value) => OnPropertyChanged(nameof(Iniciais));

    partial void OnPerfilSelecionadoChanged(Perfil value) => OnPropertyChanged(nameof(PerfilExibicao));
    partial void OnAtivoChanged(bool value) => OnPropertyChanged(nameof(EstadoExibicao));

    public string PerfilExibicao => PerfilSelecionado.ToString();
    public string EstadoExibicao => Ativo ? "Activo" : "Inactivo";

    public string? ErroNome => _validado && string.IsNullOrWhiteSpace(Nome) ? "Nome é obrigatório." : null;
    public string? ErroUsername => _validado && string.IsNullOrWhiteSpace(Username) ? "Username é obrigatório." : null;

    public string? ErroSenha
    {
        get
        {
            if (!_validado) return null;
            if (!EhEdicao && string.IsNullOrWhiteSpace(Senha)) return "Palavra-passe é obrigatória.";
            if (!string.IsNullOrWhiteSpace(Senha) && Senha.Length < 4) return "Deve ter pelo menos 4 caracteres.";
            return null;
        }
    }

    public string? ErroConfirmarSenha =>
        _validado && !string.IsNullOrWhiteSpace(Senha) && Senha != ConfirmarSenha
            ? "As palavras-passe não coincidem."
            : null;

    private bool _validado;
    public bool Confirmado { get; private set; }

    public event EventHandler? PedirFecho;

    public UtilizadorDialogViewModel(IUnitOfWork uow, IPasswordHasher hasher)
    {
        _uow = uow;
        _hasher = hasher;
    }

    public Task InicializarAsync(Usuario? paraEditar = null)
    {
        if (paraEditar is not null)
        {
            EhEdicao = true;
            UtilizadorId = paraEditar.Id;
            Nome = paraEditar.Nome;
            Username = paraEditar.Username;
            PerfilSelecionado = paraEditar.Perfil;
            Ativo = paraEditar.Ativo;
            DataRegistoExibicao = $"Registado em {paraEditar.DataCadastro:dd/MM/yyyy}";
        }
        else
        {
            EhEdicao = false;
            UtilizadorId = null;
            Nome = Username = Senha = ConfirmarSenha = string.Empty;
            PerfilSelecionado = Perfil.Atendente;
            Ativo = true;
            DataRegistoExibicao = "Novo registo";
        }

        _validado = false;
        Confirmado = false;
        ErroGeral = null;

        OnPropertyChanged(nameof(Titulo));
        OnPropertyChanged(nameof(DataRegistoExibicao));
        OnPropertyChanged(nameof(Iniciais));
        OnPropertyChanged(nameof(PerfilExibicao));
        OnPropertyChanged(nameof(EstadoExibicao));
        NotificarErros();

        return Task.CompletedTask;
    }

    [RelayCommand]
    private async Task ConfirmarAsync()
    {
        _validado = true;
        NotificarErros();

        if (ErroNome is not null || ErroUsername is not null || ErroSenha is not null || ErroConfirmarSenha is not null)
            return;

        try
        {
            var usernameNormalizado = Username.Trim().ToLower();
            var existente = await _uow.Usuarios.GetByUsernameAsync(usernameNormalizado);
            if (existente is not null && existente.Id != UtilizadorId)
            {
                ErroGeral = "Já existe um utilizador com este username.";
                return;
            }

            if (!EhEdicao)
            {
                await _uow.Usuarios.AddAsync(new Usuario
                {
                    Nome = Nome.Trim(),
                    Username = usernameNormalizado,
                    SenhaHash = _hasher.Hash(Senha),
                    Perfil = PerfilSelecionado,
                    Ativo = Ativo
                });
            }
            else
            {
                var u = await _uow.Usuarios.GetByIdAsync(UtilizadorId!.Value);
                if (u is null) return;

                u.Nome = Nome.Trim();
                u.Username = usernameNormalizado;
                u.Perfil = PerfilSelecionado;
                u.Ativo = Ativo;

                if (!string.IsNullOrWhiteSpace(Senha))
                    u.SenhaHash = _hasher.Hash(Senha);

                _uow.Usuarios.Update(u);
            }

            await _uow.SaveChangesAsync();
            Confirmado = true;
            PedirFecho?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            ErroGeral = ex.Message;
        }
    }

    [RelayCommand]
    private void Cancelar()
    {
        Confirmado = false;
        PedirFecho?.Invoke(this, EventArgs.Empty);
    }

    private void NotificarErros()
    {
        OnPropertyChanged(nameof(ErroNome));
        OnPropertyChanged(nameof(ErroUsername));
        OnPropertyChanged(nameof(ErroSenha));
        OnPropertyChanged(nameof(ErroConfirmarSenha));
    }
}
