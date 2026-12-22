namespace VestPro.WPF.ViewModels.Customers;

public class PaisOption
{
    public PaisOption(string code, string flag, string name)
    {
        Code = code;
        Flag = flag;
        Name = name;
    }

    public string Code { get; }
    public string Flag { get; }
    public string Name { get; }
    public string DisplayText => $"{Flag} {Name} ({Code})";
}

/// <summary>
/// Fonte única da lista de prefixos telefónicos por país.
/// Moçambique fica sempre no topo (país da operação), seguido dos
/// vizinhos regionais mais usados, depois o resto em ordem alfabética.
/// Não reordenar sem necessidade — a ordem é intencional (UX).
/// </summary>
public static class PaisesDisponiveis
{
    public static readonly IReadOnlyList<PaisOption> Todos = new List<PaisOption>
    {
        new("+258", "🇲🇿", "Moçambique"),
        new("+27", "🇿🇦", "África do Sul"),
        new("+244", "🇦🇴", "Angola"),
        new("+233", "🇬🇭", "Gana"),
        new("+254", "🇰🇪", "Quénia"),
        new("+256", "🇺🇬", "Uganda"),
        new("+255", "🇹🇿", "Tanzânia"),
        new("+260", "🇿🇲", "Zâmbia"),
        new("+263", "🇿🇼", "Zimbabwe"),
        new("+351", "🇵🇹", "Portugal"),
        new("+34", "🇪🇸", "Espanha"),
        new("+33", "🇫🇷", "França"),
        new("+49", "🇩🇪", "Alemanha"),
        new("+44", "🇬🇧", "Reino Unido"),
        new("+1", "🇺🇸", "Estados Unidos / Canadá"),
        new("+55", "🇧🇷", "Brasil"),
        new("+91", "🇮🇳", "Índia"),
        new("+971", "🇦🇪", "Emirados Árabes Unidos")
    };

    public static PaisOption Padrao => Todos.First(p => p.Code == "+258");
}