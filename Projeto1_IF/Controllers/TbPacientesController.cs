using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Projeto1_IF.Models;
using System.Security.Claims;

[Authorize(Roles = "Medico,Nutricionista")]
public class TbPacientesController : Controller
{
    private readonly db_IFContext _context;

    public TbPacientesController(db_IFContext context)
    {
        _context = context;
    }


    // LISTAR PACIENTES DO PROFISSIONAL LOGADO
    public async Task<IActionResult> Index()
    {
        var profissional = await BuscarProfissionalLogado();

        if (profissional == null)
            return Forbid();


        var pacientes = await _context.TbMedicoPacientes
            .Include(mp => mp.IdPacienteNavigation)
            .Where(mp => mp.IdProfissional == profissional.IdProfissional)
            .Select(mp => mp.IdPacienteNavigation)
            .ToListAsync();


        return View(pacientes);
    }



    // CREATE GET
    public IActionResult Create()
    {
        return View();
    }



    // CREATE POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TbPaciente paciente)
    {
        if (!ModelState.IsValid)
            return View(paciente);


        try
        {
            _context.TbPacientes.Add(paciente);

            await _context.SaveChangesAsync();


            var profissional = await BuscarProfissionalLogado();

            if (profissional == null)
                return Forbid();



            var vinculo = new TbMedicoPaciente
            {
                IdPaciente = paciente.IdPaciente,
                IdProfissional = profissional.IdProfissional
            };


            _context.TbMedicoPacientes.Add(vinculo);

            await _context.SaveChangesAsync();


            TempData["MensagemSucesso"] =
                "Paciente cadastrado com sucesso!";


            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex)
        {
            if (ex.InnerException is SqlException sql &&
               (sql.Number == 2601 || sql.Number == 2627))
            {
                ModelState.AddModelError(
                    "Cpf",
                    "Este CPF já está cadastrado.");
            }
            else
            {
                ModelState.AddModelError(
                    "",
                    "Erro ao salvar paciente.");
            }
        }


        return View(paciente);
    }




    // EDIT GET
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();


        var paciente = await _context.TbPacientes
            .FirstOrDefaultAsync(p => p.IdPaciente == id);


        if (paciente == null)
            return NotFound();


        if (!await UsuarioTemAcesso(id.Value))
            return Forbid();


        return View(paciente);
    }





    // EDIT POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, TbPaciente paciente)
    {

        if (id == null)
            return BadRequest();


        if (id.Value != paciente.IdPaciente)
            return NotFound();



        if (!await UsuarioTemAcesso(id.Value))
            return Forbid();



        // CPF não pode ser alterado
        ModelState.Remove("Cpf");
        ModelState.Remove("Rg");
        ModelState.Remove("Sexo");



        if (!ModelState.IsValid)
        {
            return View(paciente);
        }



        var original = await _context.TbPacientes
            .FirstOrDefaultAsync(p => p.IdPaciente == id.Value);



        if (original == null)
            return NotFound();



        // Atualiza somente campos permitidos

        original.Nome = paciente.Nome;

        original.DataNascimento =
            paciente.DataNascimento;

        original.Endereco =
            paciente.Endereco;



        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                "",
                "Erro ao atualizar paciente.");

            return View(paciente);
        }



        TempData["MensagemSucesso"] =
            "Paciente atualizado com sucesso!";


        return RedirectToAction(nameof(Index));
    }







    // DETAILS
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();


        var paciente = await _context.TbPacientes
            .FirstOrDefaultAsync(p => p.IdPaciente == id);



        if (paciente == null)
            return NotFound();



        if (!await UsuarioTemAcesso(id.Value))
            return Forbid();



        return View(paciente);
    }






    // DELETE GET
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();


        if (!await UsuarioTemAcesso(id.Value))
            return Forbid();



        var paciente = await _context.TbPacientes
            .FirstOrDefaultAsync(p => p.IdPaciente == id);



        if (paciente == null)
            return NotFound();



        return View(paciente);
    }







    // DELETE POST
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {

        if (!await UsuarioTemAcesso(id))
            return Forbid();



        var paciente = await _context.TbPacientes
            .FindAsync(id);



        if (paciente != null)
        {
            _context.TbPacientes.Remove(paciente);

            await _context.SaveChangesAsync();


            TempData["MensagemSucesso"] =
                "Paciente excluído com sucesso!";
        }



        return RedirectToAction(nameof(Index));
    }







    // VERIFICA ACESSO DO PROFISSIONAL AO PACIENTE
    private async Task<bool> UsuarioTemAcesso(int idPaciente)
    {
        var profissional = await BuscarProfissionalLogado();


        if (profissional == null)
            return false;



        return await _context.TbMedicoPacientes
            .AnyAsync(mp =>
                mp.IdPaciente == idPaciente &&
                mp.IdProfissional ==
                profissional.IdProfissional);
    }







    // BUSCAR PROFISSIONAL LOGADO
    private async Task<TbProfissional?> BuscarProfissionalLogado()
    {
        var userId =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


        if (userId == null)
            return null;



        return await _context.TbProfissionals
            .FirstOrDefaultAsync(
                p => p.IdUser == userId);
    }

}