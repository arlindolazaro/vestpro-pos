using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;

namespace VestPro.Application.Services;

public class MarcaService : IMarcaService
{
    private readonly IUnitOfWork _unitOfWork;

    public MarcaService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IEnumerable<Marca>> ListarAsync() => await _unitOfWork.Marcas.GetAllAsync();

    public async Task<Marca> CriarAsync(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new InvalidOperationException("O nome da marca é obrigatório.");

        var marca = new Marca { Nome = nome.Trim() };
        await _unitOfWork.Marcas.AddAsync(marca);
        await _unitOfWork.SaveChangesAsync();
        return marca;
    }

    public async Task AtualizarAsync(int id, string nome)
    {
        var marca = await _unitOfWork.Marcas.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Marca não encontrada.");

        if (string.IsNullOrWhiteSpace(nome))
            throw new InvalidOperationException("O nome da marca é obrigatório.");

        marca.Nome = nome.Trim();
        _unitOfWork.Marcas.Update(marca);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ExcluirAsync(int id)
    {
        var marca = await _unitOfWork.Marcas.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Marca não encontrada.");

        _unitOfWork.Marcas.Remove(marca);
        await _unitOfWork.SaveChangesAsync();
    }
}