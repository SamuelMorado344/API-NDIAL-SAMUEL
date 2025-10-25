using Application.Models;

namespace Application.Interfaces.Repositories;

public interface IProductoRepository
{
    Task BulkInsertAsync(IEnumerable<Producto> productos);
    Task<IEnumerable<Producto>> GetAllAsync();
}
