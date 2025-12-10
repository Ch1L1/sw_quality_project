using BusinessLayer.Services.Parsing.Interface;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Configuration.Attributes;
using DAL.Entities;
using System.Globalization;

namespace BusinessLayer.Services.Parsing
{
    public class CsvDatasetParser : IDatasetParser
    {
        private readonly CsvConfiguration _csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            ShouldSkipRecord = args => args.Row.ColumnCount != 8,
        };

        public Dataset Parse(string dataset)
        {
            using var reader = new StringReader(dataset);
            using var csv = new CsvReader(reader, _csvConfiguration);

            var records = csv.GetRecords<DatasetRecordRaw>().ToList();

            var parsedFundHoldings = records.Select(ParseRecord).ToList();
            return new Dataset()
            {
                Holdings = parsedFundHoldings
            };
        }

        private FundHolding ParseRecord(DatasetRecordRaw record)
        {
            return new FundHolding
            {
                Company = new Company
                {
                    Name = record.Company!,
                    Ticker = record.Ticker!
                },
                Shares = int.Parse(record.Shares!, NumberStyles.Number, new CultureInfo("en-US")),
                Weight = double.Parse(record.Weight!.Trim('%'), NumberStyles.Number, new CultureInfo("en-US"))
            };
        }

        private class DatasetRecordRaw
        {
            [Name("date")]
            public string? Date { get; set; }
            [Name("fund")]
            public string? Fund { get; set; }
            [Name("company")]
            public string? Company { get; set; }
            [Name("ticker")]
            public string? Ticker { get; set; }
            [Name("cusip")]
            public string? Cusip { get; set; }
            [Name("shares")]
            public string? Shares { get; set; }
            [Name("market value ($)")]
            public string? MarketValue { get; set; }
            [Name("weight (%)")]
            public string? Weight { get; set; }
        }
    }
}
