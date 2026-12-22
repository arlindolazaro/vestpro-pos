using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;

namespace VestPro.WPF.ViewModels;

public partial class BackupViewModel : ObservableObject
{
    private readonly string _dbPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "VestPro", "vestpro.db");

    [ObservableProperty] private string _ultimoBackup = "Nenhum backup realizado nesta sessão";
    [ObservableProperty] private string _mensagemEstado = string.Empty;
    [ObservableProperty] private bool _erro;

    public double TamanhoBaseDadosMb => File.Exists(_dbPath) ? Math.Round(new FileInfo(_dbPath).Length / 1024.0 / 1024.0, 2) : 0;

    [RelayCommand]
    private void FazerBackup()
    {
        var dialog = new SaveFileDialog
        {
            Title = "Guardar cópia de segurança",
            Filter = "Base de dados VestPro (*.db)|*.db",
            FileName = $"vestpro_backup_{DateTime.Now:yyyyMMdd_HHmmss}.db"
        };
        if (dialog.ShowDialog() != true) return;

        try
        {
            File.Copy(_dbPath, dialog.FileName, overwrite: true);
            UltimoBackup = $"Backup criado em {DateTime.Now:dd/MM/yyyy HH:mm}";
            MensagemEstado = $"Cópia guardada com sucesso em: {dialog.FileName}";
            Erro = false;
        }
        catch (Exception ex)
        {
            MensagemEstado = $"Falha ao criar backup: {ex.Message}";
            Erro = true;
        }
    }

    [RelayCommand]
    private void RestaurarBackup()
    {
        var dialog = new OpenFileDialog { Title = "Selecionar cópia de segurança", Filter = "Base de dados VestPro (*.db)|*.db" };
        if (dialog.ShowDialog() != true) return;

        var resultado = System.Windows.MessageBox.Show(
            "Restaurar substitui todos os dados actuais pelos dados do ficheiro seleccionado.\n\nA aplicação precisa de ser reiniciada. Continuar?",
            "Confirmar restauro", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Warning);
        if (resultado != System.Windows.MessageBoxResult.Yes) return;

        try
        {
            File.Copy(dialog.FileName, _dbPath, overwrite: true);
            System.Windows.MessageBox.Show("Restauro concluído. A aplicação vai fechar.", "Restauro concluído",
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            System.Windows.Application.Current.Shutdown();
        }
        catch (Exception ex)
        {
            MensagemEstado = $"Falha ao restaurar: {ex.Message}";
            Erro = true;
        }
    }
}