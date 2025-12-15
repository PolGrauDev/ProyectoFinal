using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal.DAL;
using ProyectoFinal.Models;

var builder = WebApplication.CreateBuilder(args);

// Logging en consola
builder.Logging.ClearProviders();
builder.Logging.AddConsole();


// ============================================================
// Servicios
// ============================================================
builder.Services.AddControllersWithViews();

// DbContext apuntando a la cadena de conexión en appsettings.json
builder.Services.AddDbContext<IntercambioCulturalContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("IntercambioCulturalContext"))
           .EnableSensitiveDataLogging() // Muestra los valores de los parámetros
           .EnableDetailedErrors()       // Muestra errores completos de EF
);


// Registrar UserDAL
builder.Services.AddScoped<UserDAL>();
builder.Services.AddScoped<ActividadDAL>();
builder.Services.AddScoped<IdiomaDAL>();
builder.Services.AddScoped<MensajeDAL>();

// Registrar RecetaDAL
builder.Services.AddScoped<RecetaDAL>();
builder.Services.AddScoped<PaisDAL>();



// Configuración de sesión
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "CookieAuthentication";
}).AddCookie("CookieAuthentication", options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

// ============================================================
// Middleware pipeline
// ============================================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();

// ============================================================
// Middleware global para perfil completo
// ============================================================
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value?.ToLower() ?? string.Empty;

    // Rutas públicas permitidas
    bool isPublic =
        path.StartsWith("/css") || path.StartsWith("/js") || path.StartsWith("/img") || path.StartsWith("/lib") ||
        path.Contains("/account/login") || path.Contains("/account/register") ||
        path.Contains("/home/index") || path.Contains("/usuario/modificarperfil") ||
        path.StartsWith("/help");

    if (isPublic)
    {
        await next();
        return;
    }

    var sessionId = context.Session.GetInt32("IdUsuario");
    if (sessionId.HasValue)
    {
        var userDal = context.RequestServices.GetRequiredService<UserDAL>();
        var isComplete = await userDal.IsProfileCompleteAsync(sessionId.Value);

        context.Session.SetString("ProfileComplete", isComplete ? "true" : "false");
        context.Session.SetString("Controls", isComplete ? "true" : "false");

        if (!isComplete)
        {
            context.Response.Redirect($"/Usuario/ModificarPerfil?id={sessionId.Value}");
            return;
        }
    }
    else
    {
        context.Response.Redirect("/Home/Index");
        return;
    }

    await next();
});

app.UseAuthorization();

// ============================================================
// Rutas
// ============================================================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();