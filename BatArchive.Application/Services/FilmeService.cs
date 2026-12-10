
using BatArchive.Domain.Entities;
using BatArchive.Domain.Interfaces;
using BatArchive.Domain.Exceptions;

namespace BatArchive.Application.Services;

public class FilmeService
{
    private readonly IFilmeRepository _filmeRepository;
    private readonly ISagaRepository _sagaRepository;

    public FilmeService(
        IFilmeRepository filmeRepository,
        ISagaRepository sagaRepository)
    {
        _filmeRepository = filmeRepository;
        _sagaRepository = sagaRepository;
    }

    public async Task<IEnumerable<Filme>> GetAllAsync()
    {
        return await _filmeRepository.GetAllWithSagaAsync();
    }

    public async Task<Filme?> GetByIdAsync(int id)
    {
        return await _filmeRepository.GetByIdAsync(id);
    }

    public async Task AddAsync(Filme filme)
    {
        await ValidarFilmeAsync(filme);

        await _filmeRepository.AddAsync(filme);
    }

    public async Task UpdateAsync(Filme filme)
    {
        var existente = await _filmeRepository
            .GetByIdAsync(filme.Id);

        if (existente == null)
        {
            throw new KeyNotFoundException(
                "Filme não encontrado."
            );
        }

        await ValidarFilmeAsync(filme, filme.Id);

        existente.Titulo = filme.Titulo;
        existente.AnoLancamento = filme.AnoLancamento;
        existente.DuracaoMinutos = filme.DuracaoMinutos;
        existente.Diretor = filme.Diretor;
        existente.SagaId = filme.SagaId;

        await _filmeRepository.UpdateAsync(existente);

    }

    public async Task DeleteAsync(int id)
    {
        var filme = await _filmeRepository.GetByIdAsync(id);

        if (filme == null)
        {
            throw new KeyNotFoundException(
                "Filme não encontrado."
            );
        }

        await _filmeRepository.DeleteAsync(filme);
    }

    private async Task ValidarFilmeAsync(
        Filme filme,
        int? ignorarId = null)
    {
        if (string.IsNullOrWhiteSpace(filme.Titulo) ||
            filme.Titulo.Length > 200)
        {
            throw new BusinessException(
                "Informe um título válido de até 200 caracteres."
            );
        }

        if (string.IsNullOrWhiteSpace(filme.Diretor) ||
            filme.Diretor.Length > 150)
        {
            throw new BusinessException(
                "Informe um diretor válido de até 150 caracteres."
            );
        }

        // Regra de negócio: duração válida
        if (filme.DuracaoMinutos <= 0)
        {
            throw new BusinessException(
                "A duração do filme deve ser maior que zero."
            );
        }

        // Verifica se a saga existe
        var saga = await _sagaRepository
            .GetByIdAsync(filme.SagaId);

        if (saga == null)
        {
            throw new BusinessException(
                "A saga informada não existe."
            );
        }

        // Regra de negócio: ano de lançamento
        if (filme.AnoLancamento < saga.AnoInicio)
        {
            throw new BusinessException(
                "O ano de lançamento do filme não pode ser anterior ao início da saga."
            );
        }

        // Regra de negócio: filme duplicado
        bool existe = await _filmeRepository.ExisteFilmeAsync(
            filme.Titulo,
            filme.AnoLancamento,
            filme.SagaId,
            ignorarId
        );

        if (existe)
        {
            throw new BusinessException(
                "Este filme já está cadastrado nesta saga."
            );
        }
    }
}
