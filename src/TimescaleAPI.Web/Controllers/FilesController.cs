using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TimescaleAPI.Infrastructure.Data.Data;
using TimescaleAPI.Application.Services;

namespace TimescaleAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly FileProcessingService _fileService;
        private readonly AppDbContext _context;

        public FilesController(FileProcessingService fileService, AppDbContext context)
        {
            _fileService = fileService;
            _context = context;
        }

        // 1 Загрузка CSV
        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            try
            {
                await _fileService.ProcessFileAsync(file);
                return Ok(new { message = "Файл успешно обработан и сохранен" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                // ошибки валидации
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Внутренняя ошибка: {ex.Message}");
            }
        }

        // 2 Получение списка Results с фильтрами
        [HttpGet("results")]
        public async Task<IActionResult> GetResults(
            [FromQuery] string? fileName,
            [FromQuery] DateTime? minDateFrom, [FromQuery] DateTime? minDateTo,
            [FromQuery] double? avgValueFrom, [FromQuery] double? avgValueTo,
            [FromQuery] double? avgTimeFrom, [FromQuery] double? avgTimeTo)
        {
            var query = _context.Results.AsQueryable();

            if (!string.IsNullOrEmpty(fileName))
                query = query.Where(r => r.FileName.Contains(fileName));

            if (minDateFrom.HasValue)
                query = query.Where(r => r.MinDate >= minDateFrom.Value);
            if (minDateTo.HasValue)
                query = query.Where(r => r.MinDate <= minDateTo.Value);

            if (avgValueFrom.HasValue)
                query = query.Where(r => r.AverageValue >= avgValueFrom.Value);
            if (avgValueTo.HasValue)
                query = query.Where(r => r.AverageValue <= avgValueTo.Value);

            if (avgTimeFrom.HasValue)
                query = query.Where(r => r.AverageExecutionTime >= avgTimeFrom.Value);
            if (avgTimeTo.HasValue)
                query = query.Where(r => r.AverageExecutionTime <= avgTimeTo.Value);

            var results = await query.ToListAsync();
            return Ok(results);
        }

        // 3 Последние 10 значений по имени файла
        [HttpGet("values/{fileName}")]
        public async Task<IActionResult> GetLastTenValues(string fileName)
        {
            var values = await _context.Values
                .Where(v => v.FileName == fileName)
                .OrderByDescending(v => v.Date)
                .Take(10)
                .Select(v => new { v.Date, v.ExecutionTime, v.Value })
                .ToListAsync();

            if (values.Count == 0)
                return NotFound($"Записи для файла {fileName} не найдены");

            return Ok(values);
        }
    }
}
