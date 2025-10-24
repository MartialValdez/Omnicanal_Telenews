using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;

var builder = WebApplication.CreateBuilder(args);

// ✅ Agregar servicios MVC
builder.Services.AddControllersWithViews();

// ✅ Configurar memoria para sesiones
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(1); // Tiempo de sesión
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// ✅ Configuración del pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error/Error404");
    app.UseHsts();
}

app.UseHttpsRedirection();

// ✅ Archivos estáticos (CSS, JS, imágenes)
app.UseStaticFiles();

app.UseRouting();

// ✅ Sesión
app.UseSession();

// ✅ Autorización (si planeas usar [Authorize])
app.UseAuthorization();

// ✅ Ruta por defecto al login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth2}/{action=SignIn}/{id?}");

// ✅ Ejecutar la aplicación
app.Run();
