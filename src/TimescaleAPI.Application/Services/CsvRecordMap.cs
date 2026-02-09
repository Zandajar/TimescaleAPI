using CsvHelper.Configuration;
using TimescaleAPI.Contracts.Dtos;

namespace TimescaleAPI.Application.Services
{
    public sealed class CsvRecordMap : ClassMap<CsvRecordDto>
    {
        public CsvRecordMap()
        {
            Map(m => m.DateRaw).Index(0);
            Map(m => m.ExecutionTime).Index(1);
            Map(m => m.Value).Index(2);
        }
    }
}
