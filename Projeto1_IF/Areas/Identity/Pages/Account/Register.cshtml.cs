
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Projeto1_IF.Models;

namespace Projeto1_IF.Areas.Identity.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly db_IFContext _context;


    public RegisterModel(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        RoleManager<IdentityRole> roleManager,
        db_IFContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _context = context;
    }


    [BindProperty]
    public InputModel Input { get; set; } = new();


    public string? ReturnUrl { get; set; }


    public class InputModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;


        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;


        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "As senhas não conferem.")]
        public string ConfirmPassword { get; set; } = string.Empty;


        [Required]
        public string Nome { get; set; } = string.Empty;


        [Required]
        [StringLength(11)]
        public string Cpf { get; set; } = string.Empty;


        [Required]
        public string Role { get; set; } = string.Empty;
    }



    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
    }



    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");


        if (!ModelState.IsValid)
            return Page();



        // ==========================
        // CRIA USUÁRIO IDENTITY
        // ==========================

        var user = new IdentityUser
        {
            UserName = Input.Email,
            Email = Input.Email,
            EmailConfirmed = true
        };


        var result = await _userManager.CreateAsync(
            user,
            Input.Password
        );


        Console.WriteLine($"Usuário criado: {result.Succeeded}");



        if (result.Succeeded)
        {

            // ==========================
            // CRIA ROLE
            // ==========================

            if (!await _roleManager.RoleExistsAsync(Input.Role))
            {
                await _roleManager.CreateAsync(
                    new IdentityRole(Input.Role)
                );
            }


            await _userManager.AddToRoleAsync(
                user,
                Input.Role
            );


            Console.WriteLine($"Role adicionada: {Input.Role}");



            // ==========================
            // CRIA PROFISSIONAL
            // ==========================

            var profissional = new TbProfissional
            {
                Nome = Input.Nome,

                Cpf = Input.Cpf,


                // ligação com AspNetUsers
                IdUser = user.Id,


                // Médico = 1
                // Nutricionista = 2
                IdTipoProfissional =
                    Input.Role == "Medico" ? 1 : 2,


                // IDs existentes no banco
                IdContrato = 2,

                IdCidade = 1099,


                // campos obrigatórios
                Numero = "0",

                Bairro = "Não informado",

                Cep = "00000000"
            };



            Console.WriteLine("Vai salvar profissional");

            Console.WriteLine($"Nome: {profissional.Nome}");
            Console.WriteLine($"CPF: {profissional.Cpf}");
            Console.WriteLine($"IdUser: {profissional.IdUser}");
            Console.WriteLine($"Tipo: {profissional.IdTipoProfissional}");



            _context.TbProfissionals.Add(profissional);


            await _context.SaveChangesAsync();



            Console.WriteLine("Profissional salvo com sucesso");



            // ==========================
            // LOGIN AUTOMÁTICO
            // ==========================

            await _signInManager.SignInAsync(
                user,
                isPersistent: false
            );


            return LocalRedirect(returnUrl);
        }



        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(
                string.Empty,
                error.Description
            );
        }


        return Page();
    }
}

