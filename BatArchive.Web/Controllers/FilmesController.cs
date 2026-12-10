using BatArchive.Application.Services;
using BatArchive.Domain.Entities;
using BatArchive.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BatArchive.Web.Controllers;

public class FilmesController : Controller
{
    private readonly FilmeService _filmeService;
    private readonly SagaService _sagaService;

    public FilmesController(
        FilmeService filmeService,
        SagaService sagaService)
    {
        _filmeService = filmeService;
        _sagaService = sagaService;
    }

    // Listagem
    public async Task<IActionResult> Index()
    {
        var filmes = await _filmeService.GetAllAsync();

        return View(filmes);
    }

    // Detalhes
    public async Task<IActionResult> Details(int id)
    {
        var filme = await _filmeService.GetByIdAsync(id);

        if (filme == null)
            return NotFound();

        filme.Saga = (await _sagaService
            .GetByIdAsync(filme.SagaId))!;

        return View(filme);
    }

    // Exibe o formulário de cadastro
    public async Task<IActionResult> Create()
    {
        await CarregarSagasAsync();

        return View(new Filme());
    }

    // Processa o cadastro
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Titulo,AnoLancamento,DuracaoMinutos,Diretor,SagaId")]
        Filme filme)
    {
        ModelState.Remove(nameof(Filme.Saga));

        if (ModelState.IsValid)
        {
            try
            {
                await _filmeService.AddAsync(filme);

                TempData["Sucesso"] = "Filme cadastrado com sucesso!";

                return RedirectToAction(nameof(Index));
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CarregarSagasAsync(filme.SagaId);

        return View(filme);
    }

    // Exibe o formulário de edição
    public async Task<IActionResult> Edit(int id)
    {
        var filme = await _filmeService.GetByIdAsync(id);

        if (filme == null)
            return NotFound();

        await CarregarSagasAsync(filme.SagaId);

        return View(filme);
    }

    // Processa a edição
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Titulo,AnoLancamento,DuracaoMinutos,Diretor,SagaId")]
        Filme filme)
    {
        if (id != filme.Id)
            return BadRequest();

        ModelState.Remove(nameof(Filme.Saga));

        if (ModelState.IsValid)
        {
            try
            {
                await _filmeService.UpdateAsync(filme);

                TempData["Sucesso"] = "Filme atualizado com sucesso!";

                return RedirectToAction(nameof(Index));
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        await CarregarSagasAsync(filme.SagaId);

        return View(filme);
    }

    // Exibe a confirmação de exclusão
    public async Task<IActionResult> Delete(int id)
    {
        var filme = await _filmeService.GetByIdAsync(id);

        if (filme == null)
            return NotFound();

        filme.Saga = (await _sagaService
            .GetByIdAsync(filme.SagaId))!;

        return View(filme);
    }

    // Processa a exclusão
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _filmeService.DeleteAsync(id);

            TempData["Sucesso"] = "Filme excluído com sucesso!";
        }
        catch (BusinessException ex)
        {
            TempData["Erro"] = ex.Message;
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    // Carrega as sagas para o SelectList
    private async Task CarregarSagasAsync(int? sagaId = null)
    {
        var sagas = await _sagaService.GetAllAsync();

        ViewBag.Sagas = new SelectList(
            sagas.OrderBy(s => s.Nome),
            "Id",
            "Nome",
            sagaId
        );
    }
}
