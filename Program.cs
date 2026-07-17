using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Programacion_nivel_1.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Registrar DbContext (PostgreSQL)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Registrar HttpClient para que Blazor consuma los controladores locales
builder.Services.AddScoped(sp => 
{
    var navigationManager = sp.GetRequiredService<NavigationManager>();
    return new HttpClient { BaseAddress = new Uri(navigationManager.BaseUri) };
});

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddControllers(); // Habilitar soporte de Web API

var app = builder.Build();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<Programacion_nivel_1.Components.App>()
    .AddInteractiveServerRenderMode();
app.MapControllers(); // Mapear rutas de controladores

// Asegurar que la base de datos se cree y aplique las migraciones al iniciar
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<Programacion_nivel_1.Models.ApplicationDbContext>();
        // Esto creará la base de datos y las tablas si no existen
        context.Database.Migrate(); 
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error al migrar la base de datos.");
    }
}

app.Run();