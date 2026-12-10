using BatArchive.Application.Services;
using BatArchive.Domain.Entities;
using BatArchive.Domain.Exceptions;
using BatArchive.Web.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BatArchive.Web.Controllers.Api;

[ApiController]
[Route("api/filmes")]
public class FilmesApiController : ControllerBase
{
    private readonly FilmeService _filmeService;
    private readonly SagaService _sagaService;

    public FilmesApiController(
        FilmeService filmeService,
        SagaService sagaService)
    {
        _filmeService = filmeService;
        _sagaService = sagaService;
    }

    // GET: api/filmes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FilmeResponseDto>>> GetAll()
    {
        var filmes = await _filmeService.GetAllAsync();

        var resposta = filmes.Select(MapearResposta).ToList();

        return Ok(resposta);
    }

    // GET: api/filmes/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<FilmeResponseDto>> GetById(int id)
    {
        var filme = await _filmeService.GetByIdAsync(id);

        if (filme == null)
        {
            return NotFound(new
            {
                mensagem = "Filme não encontrado."
            });
        }

        filme.Saga = (await _sagaService
            .GetByIdAsync(filme.SagaId))!;

        return Ok(MapearResposta(filme));
    }

    // POST: api/filmes
    [HttpPost]
    public async Task<ActionResult<FilmeResponseDto>> Create(
        [FromBody] FilmeRequestDto dto)
    {
        try
        {
            var filme = new Filme
            {
                Titulo = dto.Titulo,
                AnoLancamento = dto.AnoLancamento,
                DuracaoMinutos = dto.DuracaoMinutos,
                Diretor = dto.Diretor,
                SagaId = dto.SagaId
            };

            await _filmeService.AddAsync(filme);

            filme.Saga = (await _sagaService
                .GetByIdAsync(filme.SagaId))!;

            return CreatedAtAction(
                nameof(GetById),
                new { id = filme.Id },
                MapearResposta(filme)
            );
        }
        catch (BusinessException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
    }

    // PUT: api/filmes/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] FilmeRequestDto dto)
    {
        try
        {
            var filme = new Filme
            {
                Id = id,
                Titulo = dto.Titulo,
                AnoLancamento = dto.AnoLancamento,
                DuracaoMinutos = dto.DuracaoMinutos,
                Diretor = dto.Diretor,
                SagaId = dto.SagaId
            };

            await _filmeService.UpdateAsync(filme);

            filme.Saga = (await _sagaService
                .GetByIdAsync(filme.SagaId))!;

            return Ok(MapearResposta(filme));
        }
        catch (BusinessException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                mensagem = ex.Message
            });
        }
    }

    // DELETE: api/filmes/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _filmeService.DeleteAsync(id);

            return NoContent();
        }
        catch (BusinessException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                mensagem = ex.Message
            });
        }
    }

    // Converte a entidade para o DTO de resposta
    private static FilmeResponseDto MapearResposta(Filme filme)
    {
        return new FilmeResponseDto
        {
            Id = filme.Id,
            Titulo = filme.Titulo,
            AnoLancamento = filme.AnoLancamento,
            DuracaoMinutos = filme.DuracaoMinutos,
            Diretor = filme.Diretor,
            SagaId = filme.SagaId,
            SagaNome = filme.Saga?.Nome ?? string.Empty
        };
    }
}
