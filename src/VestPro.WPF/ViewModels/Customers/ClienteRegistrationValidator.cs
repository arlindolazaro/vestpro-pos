namespace VestPro.WPF.ViewModels.Customers;

public static class ClienteRegistrationValidator
{
    public static string? Validate(string? nomeCompleto, string? codigoPais, string? numeroTelefone, bool jaExiste)
    {
        var nome = (nomeCompleto ?? string.Empty).Trim();
        if (nome.Length < 2)
            return "O nome completo deve ter pelo menos 2 caracteres.";

        if (string.IsNullOrWhiteSpace(codigoPais))
            return "Selecione o código do país.";

        var telefone = NormalizePhone(numeroTelefone);
        if (telefone.Length < 7 || telefone.Length > 15)
            return "O número de telefone deve ter entre 7 e 15 dígitos.";

        if (jaExiste)
            return "Este contacto já está registado no sistema.";

        return null;
    }

    public static string NormalizePhone(string? numeroTelefone)
    {
        if (string.IsNullOrWhiteSpace(numeroTelefone))
            return string.Empty;

        return new string(numeroTelefone.Where(char.IsDigit).ToArray());
    }
}
