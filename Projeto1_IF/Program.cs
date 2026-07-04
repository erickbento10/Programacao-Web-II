using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Projeto1_IF.Data;
using Projeto1_IF.Models;

var builder = WebApplication.CreateBuilder(args);

// Identity DB
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// App DB
builder.Services.AddDbContext<db_IFContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("db_IFContext")));

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await SeedUsersAsync(services);
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();

// =======================
// SEED CORRIGIDO
// =======================
static async Task SeedUsersAsync(IServiceProvider serviceProvider)
{
    var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles =
    {
        "Medico",
        "Nutricionista",
        "GerenteMedico",
        "GerenteNutricionista",
        "GerenteGeral"
    };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    await CriarUsuario(userManager, "medico1@if.com", "Senha123!", "Medico");
    await CriarUsuario(userManager, "medico2@if.com", "Senha123!", "Medico");

    await CriarUsuario(userManager, "nutricionista1@if.com", "Senha123!", "Nutricionista");
    await CriarUsuario(userManager, "nutricionista2@if.com", "Senha123!", "Nutricionista");

    // 🔥 CORRIGIDO (NOMES IGUAIS AO USO)
    await CriarUsuario(userManager, "gerentemedico@if.com", "Senha123!", "GerenteMedico");
    await CriarUsuario(userManager, "gerentenutricionista@if.com", "Senha123!", "GerenteNutricionista");
    await CriarUsuario(userManager, "gerentegeral@if.com", "Senha123!", "GerenteGeral");
}

// =======================
// CRIAR USUÁRIO (FORÇA ROLE CORRETA)
// =======================
static async Task CriarUsuario(
    UserManager<IdentityUser> userManager,
    string email,
    string senha,
    string role)
{
    var usuario = await userManager.FindByEmailAsync(email);

    if (usuario == null)
    {
        usuario = new IdentityUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var resultado = await userManager.CreateAsync(usuario, senha);

        if (resultado.Succeeded)
        {
            await userManager.AddToRoleAsync(usuario, role);
        }
    }
    else
    {
        // 🔥 GARANTE ROLE MESMO SE USUÁRIO JÁ EXISTIR
        if (!await userManager.IsInRoleAsync(usuario, role))
        {
            await userManager.AddToRoleAsync(usuario, role);
        }
    }
}