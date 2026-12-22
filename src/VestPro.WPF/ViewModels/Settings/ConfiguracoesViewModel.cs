using System.IO;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace VestPro.WPF.ViewModels;

public class AppSettings
{
    public string NomeLoja { get; set; } = "VestPro";
    public string Moeda { get; set; } = "MT";
}

public partial class ConfiguracoesViewModel : ObservableObject
{
    private static readonly string CaminhoConfig = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "VestPro", "config.json");

    [ObservableProperty] private string _nomeLoja = "VestPro";
    [ObservableProperty] private string _moeda = "MT";
    [ObservableProperty] private string _mensagemEstado = string.Empty;

    public ConfiguracoesViewModel() => Carregar();

    private void Carregar()
    {
        if (!File.Exists(CaminhoConfig)) return;
        try
        {
            var config = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(CaminhoConfig));
            if (config == null) return;
            NomeLoja = config.NomeLoja;
            Moeda = config.Moeda;
        }
        catch { /* ficheiro corrompido — mantém valores por omissão */ }
    }

    [RelayCommand]
    private void Guardar()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(CaminhoConfig)!);
        File.WriteAllText(CaminhoConfig, JsonSerializer.Serialize(new AppSettings { NomeLoja = NomeLoja, Moeda = Moeda }));
        MensagemEstado = "Definições guardadas com sucesso.";
    }
}