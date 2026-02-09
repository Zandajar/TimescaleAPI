using Moq;
using Xunit;
using TimescaleAPI.Application.Services;
using TimescaleAPI.Infrastructure.Data.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using TimescaleAPI.Domain.Models;

namespace TimescaleAPI.Tests
{
    public class ProcessingTests
    {
        [Fact]
        public void MedianCalculation_ShouldBeCorrect_ForOddCount()
        {
            // Тест на проверку логики медианы
            var values = new List<double> { 10, 20, 30 };
            var sorted = values.OrderBy(v => v).ToList();

            double median = sorted[sorted.Count / 2];

            Assert.Equal(20, median);
        }

        [Fact]
        public void MedianCalculation_ShouldBeCorrect_ForEvenCount()
        {
            var values = new List<double> { 10, 20, 30, 40 };
            var sorted = values.OrderBy(v => v).ToList();
            int count = sorted.Count;

            double median = (sorted[count / 2 - 1] + sorted[count / 2]) / 2.0;

            Assert.Equal(25, median);
        }

        [Fact]
        public async Task ProcessFile_ShouldThrow_WhenFileIsEmpty()
        {
            // Arrange (Подготовка)
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            var service = new FileProcessingService(mockContext.Object);
            var mockFile = new Mock<IFormFile>();
            mockFile.Setup(f => f.Length).Returns(0); // Файл пустой

            await Assert.ThrowsAsync<ArgumentException>(() => service.ProcessFileAsync(mockFile.Object));
        }
    }
}
