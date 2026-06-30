// Erick Bento Dias Ferreira

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto1_IF.Models;
using X.PagedList;
using X.PagedList.Extensions;
//[Authorize(Roles = "GerenteMedico,GerenteNutricionista,GerenteGeral")]
public class GerentesController : Controller
{
    private readonly db_IFContext _context;

    public GerentesController(db_IFContext context)
    {
        _context = context;
    }

    // GET: Gerentes
    public IActionResult Index(string searchString, int? page)
    {
        var query = _context.TbProfissionals.AsQueryable();

        if (User.IsInRole("GerenteMedico"))
            query = query.Where(p => p.IdTipoProfissional == 1);
        else if (User.IsInRole("GerenteNutricionista"))
            query = query.Where(p => p.IdTipoProfissional == 2);

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(p => p.Nome.Contains(searchString) || p.Cpf.Contains(searchString));
        }

        int pageSize = 10;
        int pageNumber = page ?? 1;

        ViewData["CurrentFilter"] = searchString;

        // Usamos ToPagedList (síncrono)
        return View(query.OrderBy(p => p.Nome).ToPagedList(pageNumber, pageSize));
    }

    // GET: Gerentes/Details/5
    public async Task<IActionResult> Details(int? idprofissional)
    {
        if (idprofissional == null)
            return NotFound();

        var tbprofissional = await _context.TbProfissionals
            .FirstOrDefaultAsync(m => m.IdProfissional == idprofissional);

        if (tbprofissional == null)
            return NotFound();

        return View(tbprofissional);
    }

    // GET: Gerentes/Edit/5
    public async Task<IActionResult> Edit(int? idprofissional)
    {
        if (idprofissional == null)
            return NotFound();

        var tbprofissional = await _context.TbProfissionals.FindAsync(idprofissional);
        if (tbprofissional == null)
            return NotFound();

        return View(tbprofissional);
    }

    // POST: Gerentes/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idprofissional, [Bind("IdProfissional,Nome,Cpf,Especialidade")] TbProfissional tbprofissional)
    {
        if (idprofissional != tbprofissional.IdProfissional)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(tbprofissional);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.TbProfissionals.Any(e => e.IdProfissional == tbprofissional.IdProfissional))
                    return NotFound();
                else
                    throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(tbprofissional);
    }

    // GET: Gerentes/Delete/5
    public async Task<IActionResult> Delete(int? idprofissional)
    {
        if (idprofissional == null)
            return NotFound();

        var tbprofissional = await _context.TbProfissionals
            .FirstOrDefaultAsync(m => m.IdProfissional == idprofissional);

        if (tbprofissional == null)
            return NotFound();

        return View(tbprofissional);
    }

    // POST: Gerentes/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idprofissional)
    {
        var tbprofissional = await _context.TbProfissionals.FindAsync(idprofissional);

        if (tbprofissional != null)
        {
            var possuiPacientes = _context.TbMedicoPacientes
                .Any(mp => mp.IdProfissional == idprofissional);

            if (possuiPacientes)
            {
                ModelState.AddModelError("", "Não é possível excluir profissional com pacientes vinculados.");
                return View(tbprofissional);
            }

            _context.TbProfissionals.Remove(tbprofissional);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
