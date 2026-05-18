using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionCafeterias.Data;
using GestionCafeterias.Models;

namespace GestionCafeterias.Controllers
{
    public class ProductosController : Controller
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        // Muestro la lista de productos
        public async Task<IActionResult> Index()
        {
            var lista = await _context.Productos.ToListAsync();
            return View(lista);
        }

        // Muestro el formulario de creación
        public IActionResult Create()
        {
            return View();
        }

        // Procesa el formulario y lo guarda en la base de datos
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NombreProducto,Categoria,Precio,Disponible")] Producto producto)
        {
            if (ModelState.IsValid)
            {
                _context.Add(producto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(producto);
        }
    }
}