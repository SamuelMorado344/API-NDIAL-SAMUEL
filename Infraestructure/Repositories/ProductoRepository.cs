using Application.Interfaces.Repositories;
using Application.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Infrastructure.Repositories;

/// <summary>
/// Repositorio encargado de manejar operaciones de base de datos para productos.
/// Incluye inserciones masivas mediante SqlBulkCopy.
/// </summary>
public class ProductoRepository : IProductoRepository
{
    private readonly IConfiguration _configuration;

    public ProductoRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private SqlConnection CreateConnection()
        => new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

    public async Task BulkInsertAsync(IEnumerable<Producto> productos)
    {
        if (productos == null)
            return;

        // Materializar la colección para evitar múltiples enumeraciones
        var productosList = productos as IList<Producto> ?? productos.ToList();
        if (!productosList.Any())
            return;

        using var connection = CreateConnection();
        await connection.OpenAsync();

        using var transaction = await connection.BeginTransactionAsync();

        // Usar using para asegurar la liberación de recursos de DataTable (CA2000)
        using var table = new DataTable();
        table.Columns.Add("Codigo", typeof(string));
        table.Columns.Add("Nombre", typeof(string));
        table.Columns.Add("Precio", typeof(decimal));
        table.Columns.Add("Stock", typeof(int));

        foreach (var p in productosList)
        {
            table.Rows.Add(p.Codigo, p.Nombre, p.Precio, p.Stock);
        }

        using var bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, (SqlTransaction)transaction)
        {
            DestinationTableName = "Productos",
            BatchSize = 1000,
            BulkCopyTimeout = 60
        };

        bulkCopy.ColumnMappings.Add("Codigo", "Codigo");
        bulkCopy.ColumnMappings.Add("Nombre", "Nombre");
        bulkCopy.ColumnMappings.Add("Precio", "Precio");
        bulkCopy.ColumnMappings.Add("Stock", "Stock");

        await bulkCopy.WriteToServerAsync(table);
        await transaction.CommitAsync();
    }

    public async Task<IEnumerable<Producto>> GetAllAsync()
    {
        const string sql = @"SELECT Id, Codigo, Nombre, Precio, Stock, FechaCreacion FROM Productos";

        using var connection = CreateConnection();
        await connection.OpenAsync();

        return await connection.QueryAsync<Producto>(sql);
    }
}
