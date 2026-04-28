using Lab_InventarioEF_C06225.Data;
using Lab_InventarioEF_C06225.Models;

namespace Lab_InventarioEF_C06225.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly AppDbContext _context;

        public ProductoRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Producto> ObtenerTodos()
        {
            return _context.Productos
                .OrderBy(producto => producto.Id)
                .ToList();
        }

        public Producto? ObtenerPorId(int id)
        {
            return _context.Productos
                .FirstOrDefault(producto => producto.Id == id);
        }

        public void Agregar(Producto producto)
        {
            if (producto == null)
            {
                return;
            }

            producto.FechaIngreso = DateTime.Now;

            _context.Productos.Add(producto);
            _context.SaveChanges();
        }

        public void Actualizar(Producto producto)
        {
            if (producto == null)
            {
                return;
            }

            Producto? productoExistente = ObtenerPorId(producto.Id);

            if (productoExistente == null)
            {
                return;
            }

            productoExistente.Nombre = producto.Nombre;
            productoExistente.Precio = producto.Precio;
            productoExistente.Categoria = producto.Categoria;
            productoExistente.Activo = producto.Activo;

            _context.SaveChanges();
        }

        public void Eliminar(int id)
        {
            Producto? producto = ObtenerPorId(id);

            if (producto == null)
            {
                return;
            }

            _context.Productos.Remove(producto);
            _context.SaveChanges();
        }
    }
}