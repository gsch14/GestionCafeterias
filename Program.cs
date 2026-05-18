using Microsoft.EntityFrameworkCore;
using GestionCafeterias.Data;

var builder = WebApplication.CreateBuilder(args);

// Registro de controladores y visitas
builder.Services.AddControllersWithViews();

// Configuro sqlo usando nuestra conexion
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Redirecciono directo al controlador de Productos
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Productos}/{action=Index}/{id?}");

app.Run();