using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto1_IF.Models;
using System.Threading.Tasks;

namespace Projeto1_IF.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly db_IFContext _dbContext;

        public AccountController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            db_IFContext dbContext)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _dbContext = dbContext;
        }

        // GET: Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string email, string password, string role)
        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser { UserName = email, Email = email };
                var result = await _userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    // garante que a role existe
                    if (!await _roleManager.RoleExistsAsync(role))
                    {
                        await _roleManager.CreateAsync(new IdentityRole(role));
                    }

                    // associa role ao usuário
                    await _userManager.AddToRoleAsync(user, role);

                    // 🔥 cria também o registro em TbProfissional
                    var profissional = new TbProfissional
                    {
                        Nome = email, // pode ajustar para pegar de um formulário mais completo
                        Cpf = "00000000000", // precisa vir do cadastro real
                        IdTipoProfissional = role == "Medico" ? 1 : 2,
                        IdUser = user.Id // vincula ao Identity
                    };

                    _dbContext.TbProfissionals.Add(profissional);
                    await _dbContext.SaveChangesAsync();

                    TempData["MensagemSucesso"] = "Usuário e profissional cadastrados com sucesso!";
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View();
        }
    }
}
