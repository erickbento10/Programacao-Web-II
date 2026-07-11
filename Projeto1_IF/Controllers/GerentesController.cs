using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto1_IF.Models;
using X.PagedList;
using X.PagedList.Extensions;

[Authorize(Roles = "GerenteMedico,GerenteNutricionista,GerenteGeral")]
public class GerentesController : Controller
{
    private readonly db_IFContext _context;

    public GerentesController(db_IFContext context)
    {
        _context = context;
    }

    public IActionResult Index(string searchString, int? page)
    {
        var query = _context.TbProfissionals.AsQueryable();

        if (User.IsInRole("GerenteMedico"))
        {
            query = query.Where(p => p.IdTipoProfissional == 1);
        }
        else if (User.IsInRole("GerenteNutricionista"))
        {
            query = query.Where(p => p.IdTipoProfissional == 2);
        }
        else if (User.IsInRole("GerenteGeral"))
        {
            // vê tudo
        }

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(p =>
              (p.Nome ?? "").Contains(searchString) ||
             (p.Cpf ?? "").Contains(searchString));
        }

        int pageSize = 10;
        int pageNumber = page ?? 1;

        ViewData["CurrentFilter"] = searchString;

        return View(query.OrderBy(p => p.Nome).ToPagedList(pageNumber, pageSize));
    }

    [Authorize(Roles = "GerenteMedico,GerenteNutricionista,GerenteGeral")]
    public async Task<IActionResult> Details(int? idprofissional)
    {
        if (idprofissional == null) return NotFound();

        var prof = await _context.TbProfissionals
            .FirstOrDefaultAsync(x => x.IdProfissional == idprofissional);

        if (prof == null) return NotFound();

        return View(prof);
    }

    [Authorize(Roles = "GerenteMedico,GerenteNutricionista,GerenteGeral")]
    public async Task<IActionResult> Edit(int? idprofissional)
    {
        if (idprofissional == null) return NotFound();

        var prof = await _context.TbProfissionals.FindAsync(idprofissional);

        if (prof == null) return NotFound();

        return View(prof);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "GerenteMedico,GerenteNutricionista,GerenteGeral")]
    public async Task<IActionResult> Edit(int idprofissional, TbProfissional tbprofissional)
    {
        if (idprofissional != tbprofissional.IdProfissional)
            return NotFound();

        if (ModelState.IsValid)
        {
            var existente = await _context.TbProfissionals
                .FirstOrDefaultAsync(p => p.IdProfissional == idprofissional);

            if (existente == null)
                return NotFound();

            existente.Nome = tbprofissional.Nome;
            existente.Cpf = tbprofissional.Cpf;
            existente.Especialidade = tbprofissional.Especialidade;
            existente.IdTipoProfissional = tbprofissional.IdTipoProfissional;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(tbprofissional);
    }

    [Authorize(Roles = "GerenteMedico,GerenteNutricionista,GerenteGeral")]
    public async Task<IActionResult> Delete(int? idprofissional)
    {
        if (idprofissional == null) return NotFound();

        var prof = await _context.TbProfissionals
            .FirstOrDefaultAsync(x => x.IdProfissional == idprofissional);

        if (prof == null) return NotFound();

        return View(prof);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "GerenteMedico,GerenteNutricionista,GerenteGeral")]
    public async Task<IActionResult> DeleteConfirmed(int? idprofissional)
    {
        var prof = await _context.TbProfissionals
            .FirstOrDefaultAsync(x => x.IdProfissional == idprofissional);

        if (prof != null)
        {
            bool temPacientes = _context.TbMedicoPacientes
                .Any(x => x.IdProfissional == idprofissional);

            if (temPacientes)
            {
                ModelState.AddModelError("", "Profissional possui pacientes vinculados.");
                return View(prof);
            }

            _context.TbProfissionals.Remove(prof);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
