using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Projeto1_IF.Data;
using Projeto1_IF.Models; // necessário para reconhecer db_IFContext

var builder = WebApplication.CreateBuilder(args);

// Contexto para Identity
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Contexto para tabelas de negócio (Pacientes, Profissionais etc.)
builder.Services.AddDbContext<db_IFContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configuração do Identity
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

// Seed de usuários e roles
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await SeedUsersAsync(services);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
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


// Método para criar usuários automaticamente
static async Task SeedUsersAsync(IServiceProvider serviceProvider)
{
    var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    // garante que as roles existem
    if (!await roleManager.RoleExistsAsync("Medico"))
        await roleManager.CreateAsync(new IdentityRole("Medico"));
    if (!await roleManager.RoleExistsAsync("Nutricionista"))
        await roleManager.CreateAsync(new IdentityRole("Nutricionista"));

    // cria médicos
    var medico1 = new IdentityUser { UserName = "medico1@if.com", Email = "medico1@if.com", EmailConfirmed = true };
    if (await userManager.FindByEmailAsync(medico1.Email) == null)
    {
        await userManager.CreateAsync(medico1, "Senha123!");
        await userManager.AddToRoleAsync(medico1, "Medico");
        Console.WriteLine("Usuário medico1@if.com criado.");
    }

    var medico2 = new IdentityUser { UserName = "medico2@if.com", Email = "medico2@if.com", EmailConfirmed = true };
    if (await userManager.FindByEmailAsync(medico2.Email) == null)
    {
        await userManager.CreateAsync(medico2, "Senha123!");
        await userManager.AddToRoleAsync(medico2, "Medico");
        Console.WriteLine("Usuário medico2@if.com criado.");
    }

    // cria nutricionistas
    var nutri1 = new IdentityUser { UserName = "nutricionista1@if.com", Email = "nutricionista1@if.com", EmailConfirmed = true };
    if (await userManager.FindByEmailAsync(nutri1.Email) == null)
    {
        await userManager.CreateAsync(nutri1, "Senha123!");
        await userManager.AddToRoleAsync(nutri1, "Nutricionista");
        Console.WriteLine("Usuário nutricionista1@if.com criado.");
    }

    var nutri2 = new IdentityUser { UserName = "nutricionista2@if.com", Email = "nutricionista2@if.com", EmailConfirmed = true };
    if (await userManager.FindByEmailAsync(nutri2.Email) == null)
    {
        await userManager.CreateAsync(nutri2, "Senha123!");
        await userManager.AddToRoleAsync(nutri2, "Nutricionista");
        Console.WriteLine("Usuário nutricionista2@if.com criado.");
    }
}
