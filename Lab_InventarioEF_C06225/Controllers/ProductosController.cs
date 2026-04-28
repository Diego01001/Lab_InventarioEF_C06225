using Lab_InventarioEF_C06225.Models;
using Lab_InventarioEF_C06225.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Lab_InventarioEF_C06225.Controllers
{
    public class ProductosController : Controller
    {
        private readonly IProductoRepository _productoRepository;

        public ProductosController(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        public IActionResult Index()
        {
            IEnumerable<Producto> productos = _productoRepository.ObtenerTodos();
            return View(productos);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Producto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Producto producto)
        {
            if (!ModelState.IsValid)
            {
                return View(producto);
            }

            _productoRepository.Agregar(producto);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Producto? producto = _productoRepository.ObtenerPorId(id);

            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Producto producto)
        {
            if (!ModelState.IsValid)
            {
                return View(producto);
            }

            Producto? productoExistente = _productoRepository.ObtenerPorId(producto.Id);

            if (productoExistente == null)
            {
                return NotFound();
            }

            _productoRepository.Actualizar(producto);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            Producto? producto = _productoRepository.ObtenerPorId(id);

            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            Producto? producto = _productoRepository.ObtenerPorId(id);

            if (producto == null)
            {
                return NotFound();
            }

            _productoRepository.Eliminar(id);
            return RedirectToAction(nameof(Index));
        }
    }
}