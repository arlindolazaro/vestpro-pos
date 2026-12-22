using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;

namespace VestPro.WPF.ViewModels;

public partial class SobreViewModel : ObservableObject
{
    public string CaminhoBancaDados { get; } =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "VestPro", "vestpro.db");
}