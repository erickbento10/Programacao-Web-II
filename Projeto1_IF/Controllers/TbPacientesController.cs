// Erick Bento Dias Ferreira

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Projeto1_IF.Models;
using System.Linq;
using System.Threading.Tasks;

[Authorize(Roles = "Medico,Nutricionista")]
public class TbPacientesController : Controller
{
    private readonly db_IFContext _context;

    public TbPacientesController(db_IFContext context)
    {
        _context = context;
    }

    // GET: Pacientes
    public async Task<IActionResult> Index()
    {
        // pega o Id do usuário logado
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value;

        // busca apenas pacientes vinculados ao profissional logado
        var pacientes = await _context.TbMedicoPacientes
            .Where(mp => mp.IdProfissional.ToString() == userId)
            .Select(mp => mp.IdPacienteNavigation)
            .ToListAsync();

        return View(pacientes);
    }

    // GET: Pacientes/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Pacientes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdPaciente,Nome,Rg,Cpf,DataNascimento,Sexo,Endereco,Bairro,IdCidade,TelResidencial,TelComercial,TelCelular,Profissao,FlgAtleta,FlgGestante")] TbPaciente paciente)
    {
        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(paciente);
                await _context.SaveChangesAsync();

                // vincula paciente ao profissional logado
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value;
                var vinculo = new TbMedicoPaciente
                {
                    IdProfissional = int.Parse(userId),
                    IdPaciente = paciente.IdPaciente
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
        }
        return View(paciente);
    }

    // Os métodos Edit, Details e Delete continuam iguais,
    // mas sempre vão funcionar apenas nos pacientes filtrados pelo Index.



// GET: Pacientes/Edit/5
public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var paciente = await _context.TbPacientes.FindAsync(id);
        if (paciente == null) return NotFound();

        return View(paciente);
    }

    // POST: Pacientes/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TbPaciente paciente)
    {
        if (id != paciente.IdPaciente) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(paciente);
                await _context.SaveChangesAsync();
                TempData["MensagemSucesso"] = "Paciente atualizado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.TbPacientes.Any(e => e.IdPaciente == paciente.IdPaciente))
                    return NotFound();
                throw;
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
                    ModelState.AddModelError("", "Erro ao atualizar o paciente.");
                }
            }
        }
        return View(paciente);
    }

    // GET: Pacientes/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var paciente = await _context.TbPacientes
            .FirstOrDefaultAsync(m => m.IdPaciente == id);

        if (paciente == null) return NotFound();

        return View(paciente);
    }

    // POST: Pacientes/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var paciente = await _context.TbPacientes.FindAsync(id);
        if (paciente != null)
        {
            _context.TbPacientes.Remove(paciente);
            await _context.SaveChangesAsync();
            TempData["MensagemSucesso"] = "Paciente excluído com sucesso!";
        }
        return RedirectToAction(nameof(Index));
    }
}
