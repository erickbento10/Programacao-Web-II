// Erick Bento Dias Ferreira

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto1_IF.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Projeto1_IF.Controllers
{
    public class TbProfissionalsController : Controller
    {
        private readonly db_IFContext _context;

        public TbProfissionalsController(db_IFContext context)
        {
            _context = context;
        }

        // GET: /Profissionals
        [Authorize(Roles = "GerenteMedico,GerenteNutricionista,GerenteGeral")]
        public async Task<IActionResult> Index()
        {
            var profissionais = await _context.TbProfissionals.ToListAsync();
            return View(profissionais);
        }

        // GET: /Profissionals/Create
        [Authorize(Roles = "Medico,Nutricionista")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Profissionals/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Medico,Nutricionista")]
        public async Task<IActionResult> Create(TbProfissional profissional)
        {
            if (ModelState.IsValid)
            {
                _context.Add(profissional);
                await _context.SaveChangesAsync();
                TempData["MensagemSucesso"] = "Profissional cadastrado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            return View(profissional);
        }

        // GET: /Profissionals/Edit/5
        [Authorize(Roles = "Medico,Nutricionista,GerenteMedico,GerenteNutricionista,GerenteGeral")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var profissional = await _context.TbProfissionals.FindAsync(id);
            if (profissional == null) return NotFound();

            return View(profissional);
        }

        // POST: /Profissionals/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Medico,Nutricionista,GerenteMedico,GerenteNutricionista,GerenteGeral")]
        public async Task<IActionResult> Edit(int id, TbProfissional profissional)
        {
            if (id != profissional.IdProfissional) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Bloqueio de CPF para Médicos e Nutricionistas
                    if (User.IsInRole("Medico") || User.IsInRole("Nutricionista"))
                    {
                        var original = await _context.TbProfissionals
                            .AsNoTracking()
                            .FirstOrDefaultAsync(p => p.IdProfissional == id);

                        if (original == null) return NotFound();

                        profissional.Cpf = original.Cpf; // mantém CPF original
                    }

                    _context.Update(profissional);
                    await _context.SaveChangesAsync();
                    TempData["MensagemSucesso"] = "Profissional atualizado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TbProfissionals.Any(e => e.IdProfissional == profissional.IdProfissional))
                        return NotFound();
                    else
                        throw;
                }
            }
            return View(profissional);
        }

        // GET: /Profissionals/Delete/5
        [Authorize(Roles = "GerenteMedico,GerenteNutricionista,GerenteGeral")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var profissional = await _context.TbProfissionals
                .FirstOrDefaultAsync(m => m.IdProfissional == id);
            if (profissional == null) return NotFound();

            return View(profissional);
        }

        // POST: /Profissionals/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "GerenteMedico,GerenteNutricionista,GerenteGeral")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var profissional = await _context.TbProfissionals
                .Include(p => p.TbMedicoPacientes)
                .FirstOrDefaultAsync(p => p.IdProfissional == id);

            if (profissional != null)
            {
                if (profissional != null && profissional.TbMedicoPacientes.Any())
                {
                    TempData["MensagemErro"] = "Não é possível excluir profissional com pacientes vinculados.";
                    return RedirectToAction(nameof(Index));
                }

                _context.TbProfissionals.Remove(profissional);
                await _context.SaveChangesAsync();
                TempData["MensagemSucesso"] = "Profissional excluído com sucesso!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
