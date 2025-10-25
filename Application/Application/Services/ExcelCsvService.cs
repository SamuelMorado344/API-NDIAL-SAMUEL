using Application.Interfaces.Repositories;
using Application.Models;
using ExcelDataReader;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace Application.Services
{
    public interface IExcelCsvService
    {
        Task<List<Producto>> ImportarDesdeExcelAsync(Stream excelStream);
        Task<MemoryStream> ExportarACsvAsync();
    }

    public class ExcelCsvService : IExcelCsvService
    {
        private readonly IProductoRepository _productoRepository;
        private readonly ILogger<ExcelCsvService> _logger;

        public ExcelCsvService(IProductoRepository productoRepository, ILogger<ExcelCsvService> logger)
        {
            _productoRepository = productoRepository;
            _logger = logger;
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        }

        public async Task<List<Producto>> ImportarDesdeExcelAsync(Stream excelStream)
        {
            var productos = new List<Producto>();

            try
            {
                using var reader = ExcelReaderFactory.CreateReader(excelStream);
                var dataSet = reader.AsDataSet();
                var table = dataSet.Tables[0];

                for (int i = 1; i < table.Rows.Count; i++)
                {
                    var row = table.Rows[i];
                    productos.Add(new Producto
                    {
                        Codigo = row[0].ToString() ?? "",
                        Nombre = row[1].ToString() ?? "",
                        Precio = decimal.Parse(row[2].ToString() ?? "0", CultureInfo.InvariantCulture),
                        Stock = int.Parse(row[3].ToString() ?? "0")
                    });
                }

                await _productoRepository.BulkInsertAsync(productos);
                _logger.LogInformation("Importados {Count} productos correctamente.", productos.Count);

                return productos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al importar desde Excel");
                throw;
            }
        }

        public async Task<MemoryStream> ExportarACsvAsync()
        {
            var productos = await _productoRepository.GetAllAsync();

            using var memory = new MemoryStream();
            using var writer = new StreamWriter(memory, leaveOpen: true);
            using var csv = new CsvHelper.CsvWriter(writer, CultureInfo.InvariantCulture);

            await csv.WriteRecordsAsync(productos);
            await writer.FlushAsync();
            memory.Position = 0;

            _logger.LogInformation("Exportados {Count} productos a CSV", productos.Count());
            return memory;
        }
    }
}
