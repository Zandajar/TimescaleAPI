using System.ComponentModel.DataAnnotations;

namespace TimescaleAPI.Domain.Models
{
    // Таблица Results: интегральные показатели по файлу
    public class ProcessingResult
    {
        [Key]
        public string FileName { get; set; } = string.Empty;

        public double TimeDelta { get; set; }
        public DateTime MinDate { get; set; }
        public double AverageExecutionTime { get; set; }
        public double AverageValue { get; set; }
        public double MedianValue { get; set; }
        public double MaxValue { get; set; }
        public double MinValue { get; set; }

        // Навигационное свойство: связь "Один ко многим" (Один результат -> Много записей значений)
        public List<RecordValue> RecordValues { get; set; } = new();
    }
}
