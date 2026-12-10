using BatArchive.Application.Services;
using BatArchive.Domain.Entities;
using BatArchive.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace BatArchive.Web.Controllers;

public class SagasController : Controller
{
    private readonly SagaService _sagaService;

    public SagasController(SagaService sagaService)
    {
        _sagaService = sagaService;
    }

    // Listagem
    public async Task<IActionResult> Index()
    {
        var sagas = await _sagaService.GetAllAsync();
        return View(sagas);
    }

    // Detalhes
    public async Task<IActionResult> Details(int id)
    {
        var saga = await _sagaService.GetByIdAsync(id);

        if (saga == null)
            return NotFound();

        return View(saga);
    }

    // Exibe o formulário de cadastro
    public IActionResult Create()
    {
        return View(new Saga());
    }

    // Processa o cadastro
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Nome,Descricao,AnoInicio,AtorInicial")] Saga saga)
    {
        if (!ModelState.IsValid)
            return View(saga);

        try
        {
            await _sagaService.AddAsync(saga);

            TempData["Sucesso"] = "Saga cadastrada com sucesso!";

            return RedirectToAction(nameof(Index));
        }
        catch (BusinessException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(saga);
        }
    }

    // Exibe o formulário de edição
    public async Task<IActionResult> Edit(int id)
    {
        var saga = await _sagaService.GetByIdAsync(id);

        if (saga == null)
            return NotFound();

        return View(saga);
    }

    // Processa a edição
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Nome,Descricao,AnoInicio,AtorInicial")] Saga saga)
    {
        if (id != saga.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(saga);

        try
        {
            await _sagaService.UpdateAsync(saga);

            TempData["Sucesso"] = "Saga atualizada com sucesso!";

            return RedirectToAction(nameof(Index));
        }
        catch (BusinessException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(saga);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    // Exibe a confirmação de exclusão
    public async Task<IActionResult> Delete(int id)
    {
        var saga = await _sagaService.GetByIdAsync(id);

        if (saga == null)
            return NotFound();

        return View(saga);
    }

    // Processa a exclusão
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _sagaService.DeleteAsync(id);

            TempData["Sucesso"] = "Saga excluída com sucesso!";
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
}
