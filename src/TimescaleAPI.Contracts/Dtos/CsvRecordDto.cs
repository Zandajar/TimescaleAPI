namespace TimescaleAPI.Contracts.Dtos
{
    public class CsvRecordDto
    {
        public string DateRaw { get; set; } = string.Empty;
        public double ExecutionTime { get; set; }
        public double Value { get; set; }
    }
}
