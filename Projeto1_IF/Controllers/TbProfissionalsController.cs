// Erick Bento Dias Ferreira

using Microsoft.AspNetCore.Authorization;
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


        public TbProfissionalsController(
            db_IFContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }



        // =====================================
        // LISTAGEM
        // =====================================

        [Authorize(Roles =
            "Medico,Nutricionista,GerenteMedico,GerenteNutricionista,GerenteGeral")]
        public async Task<IActionResult> Index()
        {

            IQueryable<TbProfissional> query =
                _context.TbProfissionals;



            // Médico e Nutricionista veem somente seus dados
            if (User.IsInRole("Medico") ||
                User.IsInRole("Nutricionista"))
            {

                var userId =
                    _userManager.GetUserId(User);


                query = query.Where(p =>
                    p.IdUser == userId);
            }



            // Gerente Nutricionista
            else if (User.IsInRole("GerenteNutricionista"))
            {
                query = query.Where(p =>
                    p.IdTipoProfissional == 2);
            }



            // Gerente Médico
            else if (User.IsInRole("GerenteMedico"))
            {
                query = query.Where(p =>
                    p.IdTipoProfissional == 1);
            }



            return View(await query.ToListAsync());
        }





        // =====================================
        // MÉDICOS
        // =====================================

        [Authorize(Roles =
            "GerenteMedico,GerenteGeral")]
        public async Task<IActionResult> Medicos()
        {

            var medicos =
                await _context.TbProfissionals
                .Where(p =>
                    p.IdTipoProfissional == 1)
                .ToListAsync();


            return View(medicos);
        }





        // =====================================
        // NUTRICIONISTAS
        // =====================================

        [Authorize(Roles =
            "GerenteNutricionista,GerenteGeral")]
        public async Task<IActionResult> Nutricionistas()
        {

            var nutricionistas =
                await _context.TbProfissionals
                .Where(p =>
                    p.IdTipoProfissional == 2)
                .ToListAsync();


            return View(nutricionistas);
        }





        // =====================================
        // EDITAR - GET
        // =====================================

        [Authorize(Roles =
            "Medico,Nutricionista,GerenteMedico,GerenteNutricionista,GerenteGeral")]
        public async Task<IActionResult> Edit(int? id)
        {

            if (id == null)
                return NotFound();



            var profissional =
                await _context.TbProfissionals
                .FindAsync(id);



            if (profissional == null)
                return NotFound();



            var userId =
                _userManager.GetUserId(User);



            // Médico/Nutricionista só acessam o próprio cadastro
            if ((User.IsInRole("Medico") ||
                 User.IsInRole("Nutricionista"))
                 &&
                 profissional.IdUser != userId)
            {
                return Forbid();
            }



            return View(profissional);
        }





        // =====================================
        // EDITAR - POST
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles =
            "Medico,Nutricionista,GerenteMedico,GerenteNutricionista,GerenteGeral")]
        public async Task<IActionResult> Edit(
            int id,
            TbProfissional profissional)
        {


            if (id != profissional.IdProfissional)
                return NotFound();



            var original =
                await _context.TbProfissionals
                .FindAsync(id);



            if (original == null)
                return NotFound();




            // Bloqueia alteração do CPF
            if (User.IsInRole("Medico") ||
                User.IsInRole("Nutricionista"))
            {
                profissional.Cpf = original.Cpf;
            }




            original.Nome =
                profissional.Nome;


            original.Especialidade =
                profissional.Especialidade;


            original.CrmCrn =
                profissional.CrmCrn;


            original.Salario =
                profissional.Salario;



            await _context.SaveChangesAsync();



            TempData["MensagemSucesso"] =
                "Profissional atualizado com sucesso!";



            return RedirectToAction(nameof(Index));
        }





        // =====================================
        // DETAILS
        // =====================================

        [Authorize(Roles =
            "Medico,Nutricionista,GerenteMedico,GerenteNutricionista,GerenteGeral")]
        public async Task<IActionResult> Details(int? id)
        {

            if (id == null)
                return NotFound();



            var profissional =
                await _context.TbProfissionals
                .FirstOrDefaultAsync(
                    p => p.IdProfissional == id);



            if (profissional == null)
                return NotFound();



            var userId =
                _userManager.GetUserId(User);



            if ((User.IsInRole("Medico") ||
                 User.IsInRole("Nutricionista"))
                 &&
                 profissional.IdUser != userId)
            {
                return Forbid();
            }



            return View(profissional);
        }





        // =====================================
        // DELETE - GET
        // =====================================

        [Authorize(Roles =
            "GerenteMedico,GerenteNutricionista,GerenteGeral")]
        public async Task<IActionResult> Delete(int? id)
        {

            if (id == null)
                return NotFound();



            var profissional =
                await _context.TbProfissionals
                .FindAsync(id);



            if (profissional == null)
                return NotFound();



            return View(profissional);
        }





        // =====================================
        // DELETE - POST
        // =====================================

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles =
            "GerenteMedico,GerenteNutricionista,GerenteGeral")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {

            var profissional =
                await _context.TbProfissionals
                .Include(p => p.TbMedicoPacientes)
                .FirstOrDefaultAsync(
                    p => p.IdProfissional == id);



            if (profissional == null)
                return NotFound();




            // Não deixa excluir profissional com pacientes vinculados
            if (profissional.TbMedicoPacientes != null &&
                profissional.TbMedicoPacientes.Any())
            {

                TempData["MensagemErro"] =
                    "Este profissional não pode ser excluído porque possui pacientes vinculados.";


                return RedirectToAction(nameof(Index));
            }




            _context.TbProfissionals.Remove(profissional);



            await _context.SaveChangesAsync();




            TempData["MensagemSucesso"] =
                "Profissional excluído com sucesso!";



            return RedirectToAction(nameof(Index));
        }

    }
}