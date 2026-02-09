using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using TimescaleAPI.Infrastructure.Data.Data;
using TimescaleAPI.Domain.Models;
using TimescaleAPI.Contracts.Dtos;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;

namespace TimescaleAPI.Application.Services
{
    public class FileProcessingService
    {
        private readonly AppDbContext _context;

        public FileProcessingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task ProcessFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Файл пуст");

            var fileName = file.FileName;
            var records = new List<RecordValue>();

            var csvConfig = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ";",
                HasHeaderRecord = true,
            };

            using (var stream = new StreamReader(file.OpenReadStream()))
            using (var csv = new CsvReader(stream, csvConfig))
            {
                csv.Context.RegisterClassMap<CsvRecordMap>();
                var dtos = csv.GetRecords<CsvRecordDto>().ToList();

                if (dtos.Count < 1 || dtos.Count > 10000)
                    throw new InvalidOperationException($"Ошибка: строк в файле {dtos.Count}. Должно быть от 1 до 10000.");

                foreach (var dto in dtos)
                {
                    if (!DateTime.TryParseExact(dto.DateRaw, "yyyy-MM-ddTHH-mm-ss.ffffZ",
                        CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTime date))
                    {
                        throw new InvalidOperationException($"Неверный формат даты: {dto.DateRaw}");
                    }

                    date = date.ToUniversalTime();

                    if (date > DateTime.UtcNow || date < new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc))
                        throw new InvalidOperationException($"Дата {date} вне допустимого диапазона (2000-текущий момент).");

                    if (dto.ExecutionTime < 0 || dto.Value < 0)
                        throw new InvalidOperationException("Значения не могут быть отрицательными.");

                    records.Add(new RecordValue
                    {
                        FileName = fileName,
                        Date = date,
                        ExecutionTime = dto.ExecutionTime,
                        Value = dto.Value
                    });
                }
            }

            var sortedByValue = records.OrderBy(r => r.Value).ToList();
            int count = sortedByValue.Count;
            double median;
            if (count % 2 == 0)
            {
                median = (sortedByValue[count / 2 - 1].Value + sortedByValue[count / 2].Value) / 2.0;
            }
            else
            {
                median = sortedByValue[count / 2].Value;
            }

            var result = new ProcessingResult
            {
                FileName = fileName,
                MinDate = records.Min(r => r.Date),
                TimeDelta = (records.Max(r => r.Date) - records.Min(r => r.Date)).TotalSeconds,
                AverageExecutionTime = records.Average(r => r.ExecutionTime),
                AverageValue = records.Average(r => r.Value),
                MedianValue = median,
                MaxValue = records.Max(r => r.Value),
                MinValue = records.Min(r => r.Value),
                RecordValues = records
            };

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var existingFile = await _context.Results
                        .FirstOrDefaultAsync(r => r.FileName == fileName);

                    if (existingFile != null)
                    {
                        _context.Results.Remove(existingFile);
                        await _context.SaveChangesAsync();
                    }

                    _context.Results.Add(result);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }
    }
}
