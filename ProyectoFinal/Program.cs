using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;
using ProyectoFinal.DAL;

var builder = WebApplication.CreateBuilder(args);

// =======================================
// Servicios
// =======================================

// MVC con vistas
builder.Services.AddControllersWithViews();

// DbContext apuntando a la cadena de conexión en appsettings.json
builder.Services.AddDbContext<IntercambioCulturalContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("IntercambioCulturalContext")));

// Registrar UserDAL
builder.Services.AddScoped<UserDAL>();
builder.Services.AddScoped<ActividadDAL>();
builder.Services.AddScoped<IdiomaDAL>();
builder.Services.AddScoped<UserDAL>();

// Configuración de sesión
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// =======================================
// Construcción de la aplicación
// =======================================
var app = builder.Build();

// =======================================
// Middleware
// =======================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Activar sesión
app.UseSession();

app.UseAuthorization();

// =======================================
// Rutas
// =======================================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();