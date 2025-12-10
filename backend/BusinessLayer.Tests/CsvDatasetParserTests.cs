using BusinessLayer.Services.Parsing;
using CsvHelper;
using CsvHelper.Configuration;
using DAL.Entities;
using Shouldly;
using System.Globalization;

namespace BusinessLayer.Tests.CsvDatasetParserTests;

public class CsvDatasetParserTests
{
    [Theory]
    [MemberData(nameof(ValidFormatData))]
    public void Parse_ValidFormatCsvDataset_ReturnsExpectedResult(string csvDataset, Dataset expectedResult)
    {
        var parser = new CsvDatasetParser();

        new When(parser)
            .IsGiven(csvDataset)
            .HasCorrectHeader()
            .HasCorrectSharesAndWeightValues()
            .Then()
            .ParserReturns(expectedResult);
    }

    [Theory]
    [MemberData(nameof(InvalidHeaderData))]
    public void Parse_InvalidHeaderCsvDataset_ThrowsException(string csvDataset)
    {
        var parser = new CsvDatasetParser();

        new When(parser)
            .IsGiven(csvDataset)
            .HasIncorrectHeader()
            .Then()
            .ParserThrowsException();
    }

    [Theory]
    [MemberData(nameof(InvalidValuesData))]
    public void Parse_InvalidValuesCsvDataset_ThrowsException(string csvDataset)
    {
        var parser = new CsvDatasetParser();

        new When(parser)
            .IsGiven(csvDataset)
            .HasIncorrectSharesOrWeightValues()
            .Then()
            .ParserThrowsException();
    }


    private sealed class When
    {
        CsvDatasetParser _parser;
        Dataset? _result;
        string _csvDataset;
        bool _isExceptionThrown;

        private readonly CsvConfiguration _csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            ShouldSkipRecord = args => args.Row.ColumnCount != 8
        };

        public When(CsvDatasetParser parser)
        {
            _parser = parser;
            _csvDataset = "";
        }

        public When IsGiven(string csvDataset)
        {
            _csvDataset = csvDataset;
            return this;
        }

        public When HasCorrectHeader()
        {
            using var reader = new StringReader(_csvDataset);
            using var csv = new CsvReader(reader, _csvConfiguration);

            csv.Read();
            csv.ReadHeader();
            string[]? header = csv.HeaderRecord;
            string[]? expectedHeader = ["date", "fund", "company", "ticker", "cusip", "shares", "market value ($)", "weight (%)"];

            if (header == null || !header.SequenceEqual(expectedHeader))
            {
                throw new ArgumentException("Wrong test argument: Incorrect Header");
            }

            return this;
        }

        public When HasIncorrectHeader()
        {
            using var reader = new StringReader(_csvDataset);
            using var csv = new CsvReader(reader, _csvConfiguration);

            csv.Read();
            csv.ReadHeader();
            string[]? header = csv.HeaderRecord;
            string[]? expectedHeader = ["date", "fund", "company", "ticker", "cusip", "shares", "market value ($)", "weight (%)"];

            if (header != null && header.SequenceEqual(expectedHeader))
            {
                throw new ArgumentException("Wrong test argument: Correct Header");
            }
            return this;
        }

        public When HasCorrectSharesAndWeightValues()
        {
            using var reader = new StringReader(_csvDataset);
            using var csv = new CsvReader(reader, _csvConfiguration);

            csv.Read();
            csv.ReadHeader();

            while (csv.Read())
            {
                if (!HasRowValidSharesAndWeight(csv))
                {
                    throw new ArgumentException("Wrong test argument: Invalid values for Shares and Weight");
                }
            }
            return this;
        }
        private bool HasRowValidSharesAndWeight(CsvReader csv)
        {
            var shares = csv.GetField(5)?.Trim('"');
            var weight = csv.GetField(7)?.Trim('"').TrimEnd('%');

            bool isValid = int.TryParse(shares, NumberStyles.Number, new CultureInfo("en-US"), out _);
            isValid = isValid && double.TryParse(weight, NumberStyles.Number, new CultureInfo("en-US"), out _);

            return isValid;
        }
        public When HasIncorrectSharesOrWeightValues()
        {
            using var reader = new StringReader(_csvDataset);
            using var csv = new CsvReader(reader, _csvConfiguration);

            bool containsInvalidValues = false;

            csv.Read();
            csv.ReadHeader();

            while (csv.Read())
            {
                if (!HasRowValidSharesAndWeight(csv))
                {
                    containsInvalidValues = true;
                    break;
                }
            }

            if (!containsInvalidValues)
            {
                throw new ArgumentException("Wrong test argument: All values for Shares and Weight are valid");
            }


            return this;
        }

        public When Then()
        {
            try
            {
                _result = _parser.Parse(_csvDataset);
                _result.CreatedDate = DateTime.Today;
            }
            catch
            {
                _isExceptionThrown = true;
            }
            return this;
        }

        public void ParserReturns(Dataset expectedResult) => _result.ShouldBeEquivalentTo(expectedResult);
        public void ParserThrowsException() => _isExceptionThrown.ShouldBeTrue();
    }



    public static IEnumerable<object[]> ValidFormatData => new List<object[]>
    {
        new object[] { _csvValidFormat1, _csvValidFormat1ExpectedResult },
        new object[] { _csvValidFormat2, _csvValidFormat2ExpectedResult }
    };
    public static IEnumerable<object[]> InvalidHeaderData => new List<object[]>
    {
        new object[] { _csvInvalidHeaderInvalidValues1 },
        new object[] { _csvInvalidHeaderInvalidValues2 },
        new object[] { _csvInvalidHeaderValidValues1 },
        new object[] { _csvInvalidHeaderValidValues2 }
    };
    public static IEnumerable<object[]> InvalidValuesData => new List<object[]>
    {
        new object[] { _csvValidHeaderInvalidValues1 },
        new object[] { _csvValidHeaderInvalidValues2 },
        new object[] { _csvInvalidHeaderInvalidValues1 },
        new object[] { _csvInvalidHeaderInvalidValues2 }
    };

    private static readonly string _csvValidFormat1 = "date,fund,company,ticker,cusip,shares,market value ($),weight (%)\r\n" +
        "04/17/2025,ARKK,TESLA INC,TSLA,88160R101,\"2,329,176\",\"$562,612,462.80\",11.55%\r\n" +
        "04/17/2025,ARKK,COINBASE GLOBAL INC -CLASS A,COIN,19260Q107,\"2,140,334\",\"$368,586,918.14\",7.57%\r\n";
    private static readonly string _csvValidFormat2 = "date,fund,company,ticker,cusip,shares,market value ($),weight (%)\r\n" +
        "04/17/2025,ARKK,INTELLIA THERAPEUTICS INC,NTLA,45826J105,\"8,723,570\",\"$59,843,690.20\",1.23%\r\n" +
        "04/17/2025,ARKK,DEERE & CO,DE,244199105,\"126,872\",\"$57,399,430.24\",1.18%\r\n" +
        "04/17/2025,ARKK,TRADE DESK INC/THE -CLASS A,TTD,88339J105,\"1,143,671\",\"$55,410,859.95\",1.14%\r\n" +
        "\"Investors should carefully consider the investment objectives and risks as well as charges" +
        " and expenses of an ARK ETF before investing. This and other information are contained in the ARK...\"";
    private static readonly string _csvInvalidHeaderValidValues1 = "04/17/2025,ARKK,INTELLIA THERAPEUTICS INC,NTLA,45826J105,\"8,723,570\",\"$59,843,690.20\",1.23%\r\n" +
        "04/17/2025,ARKK,DEERE & CO,DE,244199105,\"126,872\",\"$57,399,430.24\",1.18%\r\n" +
        "04/17/2025,ARKK,TRADE DESK INC/THE -CLASS A,TTD,88339J105,\"1,143,671\",\"$55,410,859.95\",1.14%\r\n" +
        "\"Investors should carefully consider the investment objectives and risks as well as charges" +
        " and expenses of an ARK ETF before investing. This and other information are contained in the ARK...\"";
    private static readonly string _csvInvalidHeaderValidValues2 = "date,ticker,shares,fund,ahoj,company,market value ($),weight (%)\r\n" +
        "04/17/2025,ARKK,TESLA INC,TSLA,88160R101,\"2,329,176\",\"$562,612,462.80\",11.55%\r\n";
    private static readonly string _csvInvalidHeaderInvalidValues1 = "04/17/2025,ARKK,TESLA INC,TSLA,88160R101,\"2,329,176\",\"$562,612,462.80\",11.23.55%\r\n" +
        "04/17/2025,ARKK,TESLA INC,TSLA,88160R101,\"2.329.176\",\"$562,612,462.80\",11.55%\r\n";
    private static readonly string _csvInvalidHeaderInvalidValues2 = "date,fund,,,cusip,shares,market value ($),weight (%)\r\n" +
        "04/17/2025,ARKK,INTELLIA THERAPEUTICS INC,NTLA,45826J105,\"8,723,570\",\"$59,843,690.20\",1.23%\r\n" +
        "04/17/2025,ARKK,DEERE & CO,DE,244199105,\"126-872\",\"$57,399,430.24\",1.18%\r\n" +
        "04/17/2025,ARKK,TRADE DESK INC/THE -CLASS A,TTD,88339J105,\"1,143,671\",\"$55,410,859.95\",$$$1.14%\r\n" +
        "\"Investors should carefully consider the investment objectives and risks as well as charges" +
        " and expenses of an ARK ETF before investing. This and other information are contained in the ARK...\"";
    private static readonly string _csvValidHeaderInvalidValues1 = "date,fund,company,ticker,cusip,shares,market value ($),weight (%)\r\n" +
        "04/17/2025,ARKK,TESLA INC,TSLA,88160R101,\"287.80\",\"$562,612,462.80\",11.55%\r\n" +
        "04/17/2025,ARKK,COINBASE GLOBAL INC -CLASS A,COIN,19260Q107,\"2,140,334\",\"$368,586,918.14\",7.57%\r\n";
    private static readonly string _csvValidHeaderInvalidValues2 = "date,fund,company,ticker,cusip,shares,market value ($),weight (%)\r\n" +
        "04/17/2025,ARKK,TESLA INC,TSLA,88160R101,\"287,987\",\"$562,612,462.80\",abc11.55%\r\n" +
        "04/17/2025,ARKK,COINBASE GLOBAL INC -CLASS A,COIN,19260Q107,\"2,140,334\",\"$368,586,918.14\",7.57%\r\n";

    private static readonly Dataset _csvValidFormat1ExpectedResult = new Dataset
    {
        CreatedDate = DateTime.Today,
        Holdings = new List<FundHolding>()
        {
            new FundHolding()
            {
                Company = new Company { Name = "TESLA INC", Ticker = "TSLA" },
                Shares = 2329176,
                Weight = 11.55d,
            },
            new FundHolding()
            {
                Company = new Company { Name = "COINBASE GLOBAL INC -CLASS A", Ticker = "COIN" },
                Shares = 2140334,
                Weight = 7.57d,
            }
        }
    };
    private static readonly Dataset _csvValidFormat2ExpectedResult = new Dataset
    {
        CreatedDate = DateTime.Today,
        Holdings = new List<FundHolding>()
        {
            new FundHolding()
            {
                Company = new Company { Name = "INTELLIA THERAPEUTICS INC", Ticker = "NTLA" },
                Shares = 8723570,
                Weight = 1.23d,
            },
            new FundHolding()
            {
                Company = new Company { Name = "DEERE & CO", Ticker = "DE" },
                Shares = 126872,
                Weight = 1.18d,
            },
            new FundHolding()
            {
                Company = new Company { Name = "TRADE DESK INC/THE -CLASS A", Ticker = "TTD" },
                Shares = 1143671,
                Weight = 1.14d,
            }
        }
    };
}
