using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;

namespace VestPro.Application.Services;

public class CorService : ICorService
{
    private readonly IUnitOfWork _unitOfWork;

    public CorService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IEnumerable<Cor>> ListarAsync() => await _unitOfWork.Cores.GetAllAsync();

    public async Task<Cor> CriarAsync(string nome, string? codigoHex)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new InvalidOperationException("O nome da cor é obrigatório.");

        var cor = new Cor { Nome = nome.Trim(), CodigoHex = codigoHex };
        await _unitOfWork.Cores.AddAsync(cor);
        await _unitOfWork.SaveChangesAsync();
        return cor;
    }

    public async Task AtualizarAsync(int id, string nome, string? codigoHex)
    {
        var cor = await _unitOfWork.Cores.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Cor não encontrada.");

        if (string.IsNullOrWhiteSpace(nome))
            throw new InvalidOperationException("O nome da cor é obrigatório.");

        cor.Nome = nome.Trim();
        cor.CodigoHex = codigoHex;
        _unitOfWork.Cores.Update(cor);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ExcluirAsync(int id)
    {
        var cor = await _unitOfWork.Cores.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Cor não encontrada.");

        _unitOfWork.Cores.Remove(cor);
        await _unitOfWork.SaveChangesAsync();
    }
}