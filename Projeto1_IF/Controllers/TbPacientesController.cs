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

    // ======================================
    // INDEX (PACIENTES DO PROFISSIONAL LOGADO)
    // ======================================
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (userId == null)
            return Forbid();

        // 🔥 IMPORTANTE:
        // Aqui estamos assumindo que IdProfissional = Id do IdentityUser
        var profissional = await _context.TbProfissionals
            .FirstOrDefaultAsync(p => p.IdProfissional.ToString() == userId);

        if (profissional == null)
            return Forbid();

        var pacientes = await _context.TbMedicoPacientes
            .Include(mp => mp.IdPacienteNavigation)
            .Where(mp => mp.IdProfissional == profissional.IdProfissional)
            .Select(mp => mp.IdPacienteNavigation)
            .ToListAsync();

        return View(pacientes);
    }

    // ======================================
    // CREATE
    // ======================================
    public IActionResult Create()
    {
        return View();
    }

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

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Forbid();

            var profissional = await _context.TbProfissionals
                .FirstOrDefaultAsync(p => p.IdProfissional.ToString() == userId);

            if (profissional == null)
                return Forbid();

            var vinculo = new TbMedicoPaciente
            {
                IdPaciente = paciente.IdPaciente,
                IdProfissional = profissional.IdProfissional
            };

            _context.TbMedicoPacientes.Add(vinculo);
            await _context.SaveChangesAsync();

            TempData["MensagemSucesso"] = "Paciente cadastrado com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex)
        {
            if (ex.InnerException is SqlException sqlEx &&
                (sqlEx.Number == 2601 || sqlEx.Number == 2627))
            {
                ModelState.AddModelError("Cpf", "Este CPF já está cadastrado.");
            }
            else
            {
                ModelState.AddModelError("", "Erro ao salvar o paciente.");
            }
        }

        return View(paciente);
    }

    // ======================================
    // EDIT
    // ======================================
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var paciente = await _context.TbPacientes.FindAsync(id);

        if (paciente == null)
            return NotFound();

        if (!await UsuarioTemAcesso(id.Value))
            return Forbid();

        return View(paciente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TbPaciente paciente)
    {
        if (id != paciente.IdPaciente)
            return NotFound();

        if (!await UsuarioTemAcesso(id))
            return Forbid();

        if (!ModelState.IsValid)
            return View(paciente);

        _context.Update(paciente);
        await _context.SaveChangesAsync();

        TempData["MensagemSucesso"] = "Paciente atualizado com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    // ======================================
    // DELETE
    // ======================================
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        if (!await UsuarioTemAcesso(id.Value))
            return Forbid();

        var paciente = await _context.TbPacientes
            .FirstOrDefaultAsync(m => m.IdPaciente == id);

        if (paciente == null)
            return NotFound();

        return View(paciente);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!await UsuarioTemAcesso(id))
            return Forbid();

        var paciente = await _context.TbPacientes.FindAsync(id);

        if (paciente != null)
        {
            _context.TbPacientes.Remove(paciente);
            await _context.SaveChangesAsync();

            TempData["MensagemSucesso"] = "Paciente excluído com sucesso!";
        }

        return RedirectToAction(nameof(Index));
    }

    // ======================================
    // SEGURANÇA
    // ======================================
    private async Task<bool> UsuarioTemAcesso(int idPaciente)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (userId == null)
            return false;

        var profissional = await _context.TbProfissionals
            .FirstOrDefaultAsync(p => p.IdProfissional.ToString() == userId);

        if (profissional == null)
            return false;

        return await _context.TbMedicoPacientes
            .AnyAsync(mp =>
                mp.IdPaciente == idPaciente &&
                mp.IdProfissional == profissional.IdProfissional);
    }
}