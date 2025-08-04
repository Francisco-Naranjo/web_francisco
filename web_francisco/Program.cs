var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Estas dos líneas son la clave.
// Sirve archivos estáticos (HTML, CSS, JS) desde la carpeta wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

app.Run();