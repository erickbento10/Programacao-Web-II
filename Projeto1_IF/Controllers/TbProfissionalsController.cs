// Erick Bento Dias Ferreira

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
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
        private readonly UserManager<IdentityUser> _userManager;

        public TbProfissionalsController(
            db_IFContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /TbProfissionals
        [Authorize(Roles = "GerenteMedico,GerenteNutricionista,GerenteGeral")]
        public async Task<IActionResult> Index()
        {
            IQueryable<TbProfissional> query = _context.TbProfissionals;

            if (User.IsInRole("GerenteNutricionista"))
                query = query.Where(p => p.IdTipoProfissional == 2);
            else if (User.IsInRole("GerenteMedico"))
                query = query.Where(p => p.IdTipoProfissional == 1);

            var profissionais = await query.ToListAsync();
            return View(profissionais);
        }

        // GET: /TbProfissionals/Create
        [Authorize(Roles = "Medico,Nutricionista")]
        public IActionResult Create() => View();

        // POST: /TbProfissionals/Create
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

        // GET: /TbProfissionals/Edit/5
        [Authorize(Roles = "Medico,Nutricionista,GerenteMedico,GerenteNutricionista,GerenteGeral")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var profissional = await _context.TbProfissionals.FindAsync(id);
            if (profissional == null) return NotFound();

            var userId = _userManager.GetUserId(User);

            if ((User.IsInRole("Medico") || User.IsInRole("Nutricionista"))
                && profissional.IdUser != userId)
            {
                return Forbid();
            }

            return View(profissional);
        }

        // POST: /TbProfissionals/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Medico,Nutricionista,GerenteMedico,GerenteNutricionista,GerenteGeral")]
        public async Task<IActionResult> Edit(int id, TbProfissional profissional)
        {
            if (id != profissional.IdProfissional) return NotFound();

            if (!ModelState.IsValid)
            {
                var erros = ModelState.Values.SelectMany(v => v.Errors)
                                             .Select(e => e.ErrorMessage)
                                             .ToList();
                TempData["MensagemErro"] = "Erro de validação: " + string.Join(", ", erros);
                return View(profissional);
            }

            try
            {
                var original = await _context.TbProfissionals
                    .FirstOrDefaultAsync(p => p.IdProfissional == id);

                if (original == null) return NotFound();

                // Se for médico ou nutricionista, não pode alterar CPF
                if (User.IsInRole("Medico") || User.IsInRole("Nutricionista"))
                    profissional.Cpf = original.Cpf;

                // Atualiza apenas os campos permitidos
                original.Nome = profissional.Nome;
                original.IdTipoProfissional = profissional.IdTipoProfissional;
                original.Especialidade = profissional.Especialidade;
                original.CrmCrn = profissional.CrmCrn;
                original.Salario = profissional.Salario;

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

        // GET: /TbProfissionals/Details/5
        [Authorize(Roles = "Medico,Nutricionista,GerenteMedico,GerenteNutricionista,GerenteGeral")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var profissional = await _context.TbProfissionals
                .FirstOrDefaultAsync(m => m.IdProfissional == id);

            if (profissional == null) return NotFound();

            var userId = _userManager.GetUserId(User);

            if ((User.IsInRole("Medico") || User.IsInRole("Nutricionista"))
                && profissional.IdUser != userId)
            {
                return Forbid();
            }

            return View(profissional);
        }

        // GET: /TbProfissionals/Delete/5
        [Authorize(Roles = "GerenteMedico,GerenteNutricionista,GerenteGeral")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var profissional = await _context.TbProfissionals
                .FirstOrDefaultAsync(m => m.IdProfissional == id);

            if (profissional == null) return NotFound();

            return View(profissional);
        }

        // POST: /TbProfissionals/Delete/5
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
                if (profissional.TbMedicoPacientes.Any())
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
