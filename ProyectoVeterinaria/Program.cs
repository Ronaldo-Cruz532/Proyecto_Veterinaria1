var builder = WebApplication.CreateBuilder(args);

// Habilitar MVC con controladores y vistas
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Habilitar archivos estáticos (css, js, imágenes)
app.UseStaticFiles();

// Habilitar enrutamiento
app.UseRouting();

// Habilitar autorización si la usas (no obligatorio ahora)
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Admin}/{action=Index}");

// Ruta por defecto al Home/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}"
);


app.Run();
