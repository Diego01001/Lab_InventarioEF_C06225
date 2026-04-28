using Lab_InventarioEF_C06225.Models;

namespace Lab_InventarioEF_C06225.Repositories
{
    public interface IProductoRepository
    {
        IEnumerable<Producto> ObtenerTodos();

        Producto? ObtenerPorId(int id);

        void Agregar(Producto producto);

        void Actualizar(Producto producto);

        void Eliminar(int id);
    }
}