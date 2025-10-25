using Application.Interfaces;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
//[Authorize]
public class ExcelCsvController : ControllerBase
{
    private readonly IExcelCsvService _excelCsvService;

    public ExcelCsvController(IExcelCsvService excelCsvService)
    {
        _excelCsvService = excelCsvService;
    }

    /// <summary>
    /// Importa productos desde un archivo Excel (.xlsx)
    /// </summary>
    [HttpPost("importar")]
    [RequestSizeLimit(10_000_000)] // 10 MB
    public async Task<IActionResult> ImportarExcel(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Debe subir un archivo Excel válido.");

        using var stream = file.OpenReadStream();
        var productos = await _excelCsvService.ImportarDesdeExcelAsync(stream);

        return Ok(new
        {
            Mensaje = $"Importados {productos.Count} productos correctamente.",
            Productos = productos
        });
    }

    /// <summary>
    /// Exporta los productos existentes en la base a un archivo CSV.
    /// </summary>
    [HttpGet("exportar")]
    public async Task<IActionResult> ExportarCsv()
    {
        var memory = await _excelCsvService.ExportarACsvAsync();
        return File(memory, "text/csv", $"productos_{DateTime.Now:yyyyMMddHHmmss}.csv");
    }
}
