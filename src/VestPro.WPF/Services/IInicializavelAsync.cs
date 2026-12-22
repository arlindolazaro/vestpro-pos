namespace VestPro.WPF.Services;

/// <summary>
/// ViewModels que precisam recarregar dados do banco toda vez que
/// se tornam a tela activa (não apenas na primeira criação).
/// </summary>
public interface IInicializavelAsync
{
    Task InicializarAsync();
}