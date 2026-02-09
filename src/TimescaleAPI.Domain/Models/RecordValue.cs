using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TimescaleAPI.Domain.Models
{
    public class RecordValue
    {
        [Key]
        public int Id { get; set; }

        public DateTime Date { get; set; }
        public double ExecutionTime { get; set; }
        public double Value { get; set; }

        // Внешний ключ, указывающий на ProcessingResult
        [ForeignKey("ProcessingResult")]
        public string FileName { get; set; } = string.Empty;

        // Ссылка на родительский объект
        public ProcessingResult? ProcessingResult { get; set; }
    }
}
