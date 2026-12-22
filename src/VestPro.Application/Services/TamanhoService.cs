using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;

namespace VestPro.Application.Services;

public class TamanhoService : ITamanhoService
{
    private readonly IUnitOfWork _unitOfWork;

    public TamanhoService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IEnumerable<Tamanho>> ListarAsync() => await _unitOfWork.Tamanhos.GetAllAsync();

    public async Task<Tamanho> CriarAsync(string nome, int ordem)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new InvalidOperationException("O nome do tamanho é obrigatório.");

        var tamanho = new Tamanho { Nome = nome.Trim(), Ordem = ordem };
        await _unitOfWork.Tamanhos.AddAsync(tamanho);
        await _unitOfWork.SaveChangesAsync();
        return tamanho;
    }

    public async Task AtualizarAsync(int id, string nome, int ordem)
    {
        var tamanho = await _unitOfWork.Tamanhos.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Tamanho não encontrado.");

        if (string.IsNullOrWhiteSpace(nome))
            throw new InvalidOperationException("O nome do tamanho é obrigatório.");

        tamanho.Nome = nome.Trim();
        tamanho.Ordem = ordem;
        _unitOfWork.Tamanhos.Update(tamanho);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ExcluirAsync(int id)
    {
        var tamanho = await _unitOfWork.Tamanhos.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Tamanho não encontrado.");

        _unitOfWork.Tamanhos.Remove(tamanho);
        await _unitOfWork.SaveChangesAsync();
    }
}