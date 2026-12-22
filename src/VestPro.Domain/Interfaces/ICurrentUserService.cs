using VestPro.Domain.Entities;

namespace VestPro.Domain.Interfaces;

public interface ICurrentUserService
{
    Usuario? UsuarioAtual { get; }
    void DefinirUsuarioAtual(Usuario usuario);
    void Limpar();
}