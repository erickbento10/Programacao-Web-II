using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto1_IF.Models;

namespace Projeto1_IF.Controllers
{
    public class TbProfissionalsController : Controller
    {
        private readonly db_IFContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public TbProfissionalsController(db_IFContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Profissionals
        public async Task<IActionResult> Index()
        {
            var profissionais = await _context.TbProfissionals.ToListAsync();
            return View(profissionais);
        }

        // GET: /Profissionals/Medicos
        public async Task<IActionResult> Medicos()
        {
            var medicos = await _context.TbProfissionals
                .Where(p => p.IdTipoProfissional == 1)
                .ToListAsync();

            return View("Index", medicos);
        }

        // GET: /Profissionals/Nutricionistas
        public async Task<IActionResult> Nutricionistas()
        {
            var nutricionistas = await _context.TbProfissionals
                .Where(p => p.IdTipoProfissional == 2)
                .ToListAsync();

            return View("Index", nutricionistas);
        }

        // GET: /Profissionals/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Profissionals/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TbProfissional profissional, string password)
        {
            if (ModelState.IsValid)
            {
                // Usa CPF como UserName e gera um e-mail fictício só para o Identity
                var user = new IdentityUser
                {
                    UserName = profissional.Cpf,
                    Email = $"{profissional.Cpf}@fake.local"
                };

                var result = await _userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    profissional.IdUser = user.Id;
                    _context.Add(profissional);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
            }
            return View(profissional);
        }

        // GET: /Profissionals/Edit/5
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
        public async Task<IActionResult> Edit(int id, TbProfissional profissional)
        {
            if (id != profissional.IdProfissional) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(profissional);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TbProfissionals.Any(e => e.IdProfissional == profissional.IdProfissional))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(profissional);
        }

        // GET: /Profissionals/Delete/5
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
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var profissional = await _context.TbProfissionals.FindAsync(id);
            if (profissional != null)
            {
                _context.TbProfissionals.Remove(profissional);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
