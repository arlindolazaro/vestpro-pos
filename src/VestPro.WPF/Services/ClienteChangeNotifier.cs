namespace VestPro.WPF.Services;

public class ClienteChangeNotifier
{
    public event Action? ClientesAtualizados;

    public void NotifyClientesAtualizados()
    {
        ClientesAtualizados?.Invoke();
    }
}
