using BusinessLayer.Models;
using BusinessLayer.Services;
using Shouldly;

namespace BusinessLayer.Tests.FundHoldingComparerServiceTests;

public class FundHoldingComparerServiceTests
{

    [Theory]
    [MemberData(nameof(ComparerTestData))]
    public void Compare_TwoDatasets_ReturnsExpectedDifferences(List<HoldingDTO> oldHoldings, List<HoldingDTO> newHoldings, DifferenceDTO expectedResult)
    {
        var comparerService = new FundHoldingComparerService();

        new When(comparerService)
            .IsGiven(oldHoldings, newHoldings)
            .Then()
            .ComparerReturns(expectedResult);
    }


    private sealed class When
    {
        FundHoldingComparerService _comparerService;
        List<HoldingDTO>? _oldHoldings;
        List<HoldingDTO>? _newHoldings;
        DifferenceDTO? _result;
        public When(FundHoldingComparerService comparerService)
        {
            _comparerService = comparerService;
        }

        public When IsGiven(List<HoldingDTO> oldHoldings, List<HoldingDTO> newHoldings)
        {
            _oldHoldings = oldHoldings;
            _newHoldings = newHoldings;
            return this;
        }

        public When Then()
        {
            _result = _comparerService.Compare(_oldHoldings!, _newHoldings!);
            return this;
        }

        public void ComparerReturns(DifferenceDTO expectedResult) => _result.ShouldBeEquivalentTo(expectedResult);
    }

    public static IEnumerable<object[]> ComparerTestData => new List<object[]>
    {
        new object[] { _oldHoldingsData1, _newHoldingsData1, _expectedDifference1 }
    };


    private static List<HoldingDTO> _oldHoldingsData1 => new List<HoldingDTO>
    {
        new HoldingDTO { CompanyName = "Shopify Inc", Shares = 900000, Weight = 9.15, Ticker = "SHOP" },
        new HoldingDTO { CompanyName = "Coinbase", Shares = 384405, Weight = 8.07, Ticker = "COIN" }
    };

    private static List<HoldingDTO> _newHoldingsData1 => new List<HoldingDTO>
    {
        new HoldingDTO { CompanyName = "Shopify Inc", Shares = 1200000, Weight = 10.25 , Ticker = "SHOP"},
        new HoldingDTO { CompanyName = "Coinbase", Shares = 250000, Weight = 6.7 , Ticker = "COIN"},
        new HoldingDTO { CompanyName = "New Tech Corp", Shares = 50000, Weight = 0.5 , Ticker = "NEWC"}
    };

    private static DifferenceDTO _expectedDifference1 => new DifferenceDTO
    {
        NewPositions = new List<HoldingDTO>
        {
            new HoldingDTO { CompanyName = "New Tech Corp", Shares = 50000, Weight = 0.5, Ticker = "NEWC" }
        },
        ReducedPositions = new List<HoldingChangeDTO>
        {
            new HoldingChangeDTO { CompanyName = "Coinbase", Ticker = "COIN", Shares = 250000, Weight = 6.7, PercentageChange = 34.96 }
        },
        IncreasedPositions = new List<HoldingChangeDTO>
        {
            new HoldingChangeDTO { CompanyName = "Shopify Inc", Ticker = "SHOP", Shares = 1200000, Weight = 10.25, PercentageChange = 33.33}
        }
    };
}
