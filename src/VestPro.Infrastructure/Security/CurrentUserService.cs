using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;

namespace VestPro.Infrastructure.Security;

public class CurrentUserService : ICurrentUserService
{
    public Usuario? UsuarioAtual { get; private set; }

    public void DefinirUsuarioAtual(Usuario usuario) => UsuarioAtual = usuario;

    public void Limpar() => UsuarioAtual = null;
}