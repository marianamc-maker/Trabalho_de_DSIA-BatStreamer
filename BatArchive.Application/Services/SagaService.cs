
using BatArchive.Domain.Entities;
using BatArchive.Domain.Interfaces;
using BatArchive.Domain.Exceptions;

namespace BatArchive.Application.Services;

public class SagaService
{
    private readonly ISagaRepository _sagaRepository;
    private readonly IFilmeRepository _filmeRepository;

    public SagaService(
        ISagaRepository sagaRepository,
        IFilmeRepository filmeRepository)
    {
        _sagaRepository = sagaRepository;
        _filmeRepository = filmeRepository;
    }

    public async Task<IEnumerable<Saga>> GetAllAsync()
    {
        return await _sagaRepository.GetAllAsync();
    }

    public async Task<Saga?> GetByIdAsync(int id)
    {
        return await _sagaRepository.GetByIdAsync(id);
    }

    public async Task AddAsync(Saga saga)
    {
        ValidarSaga(saga);

        await _sagaRepository.AddAsync(saga);
    }

    public async Task UpdateAsync(Saga saga)
    {
        var existente = await _sagaRepository
            .GetByIdAsync(saga.Id);

        if (existente == null)
        {
            throw new KeyNotFoundException(
                "Saga não encontrada."
            );
        }

        ValidarSaga(saga);

        // Verifica os anos dos filmes vinculados
        var filmes = await _filmeRepository.GetAllAsync();

        if (filmes.Any(f =>
            f.SagaId == saga.Id &&
            f.AnoLancamento < saga.AnoInicio))
        {
            throw new BusinessException(
                "O ano de início da saga não pode ser posterior ao lançamento de um filme vinculado."
            );
        }

        existente.Nome = saga.Nome;
        existente.Descricao = saga.Descricao;
        existente.AnoInicio = saga.AnoInicio;
        existente.AtorInicial = saga.AtorInicial;

        await _sagaRepository.UpdateAsync(existente);
    }

    public async Task DeleteAsync(int id)
    {
        var saga = await _sagaRepository.GetByIdAsync(id);

        if (saga == null)
        {
            throw new KeyNotFoundException(
                "Saga não encontrada."
            );
        }

        if (await _sagaRepository.PossuiFilmesAsync(id))
        {
            throw new BusinessException(
                "Não é possível excluir uma saga que possui filmes vinculados."
            );
        }

        await _sagaRepository.DeleteAsync(saga);
    }

    private static void ValidarSaga(Saga saga)
    {
        if (string.IsNullOrWhiteSpace(saga.Nome) ||
            saga.Nome.Length > 150)
        {
            throw new BusinessException(
                "Informe um nome válido de até 150 caracteres."
            );
        }

        if (string.IsNullOrWhiteSpace(saga.Descricao) ||
            saga.Descricao.Length > 1000)
        {
            throw new BusinessException(
                "Informe uma descrição válida de até 1000 caracteres."
            );
        }

        if (string.IsNullOrWhiteSpace(saga.AtorInicial) ||
            saga.AtorInicial.Length > 150)
        {
            throw new BusinessException(
                "Informe um ator inicial válido de até 150 caracteres."
            );
        }

        if (saga.AnoInicio < 1900)
        {
            throw new BusinessException(
                "O ano de início da saga deve ser igual ou superior a 1900."
            );
        }
    }
}
