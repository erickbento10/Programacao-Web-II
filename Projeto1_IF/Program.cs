using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Projeto1_IF.Data;
using Projeto1_IF.Models;

var builder = WebApplication.CreateBuilder(args);

//
// ==========================
// CONNECTION STRINGS
// ==========================
//

var identityConnection = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection não encontrada");

var appConnection = builder.Configuration.GetConnectionString("db_IFContext")
    ?? throw new InvalidOperationException("db_IFContext não encontrada");

//
// ==========================
// DB CONTEXTS
// ==========================
//

// Identity (login, roles)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(identityConnection));

// Sistema principal (tabelas do professor)
builder.Services.AddDbContext<db_IFContext>(options =>
    options.UseSqlServer(appConnection));

//
// ==========================
// IDENTITY
// ==========================
//

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>() // 🔥 importante para Roles funcionar
.AddEntityFrameworkStores<ApplicationDbContext>();

//
// ==========================
// MVC
// ==========================
//

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

//
// ==========================
// PIPELINE HTTP
// ==========================
//

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // 🔥 TEM QUE VIR ANTES DO Authorization
app.UseAuthorization();

//
// ==========================
// ROUTES
// ==========================
//

// Rota padrão para controllers
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Razor Pages (Identity usa isso)
app.MapRazorPages();

app.Run();
