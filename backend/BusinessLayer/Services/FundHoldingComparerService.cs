using BusinessLayer.Models;
using BusinessLayer.Services.Interface;
using DAL.Entities;

namespace BusinessLayer.Services;

public class FundHoldingComparerService : IFundHoldingComparerService
{
    public DifferenceDTO Compare(List<HoldingDTO> oldHoldings, List<HoldingDTO> newHoldings)
    {
        var differences = new DifferenceDTO();

        var oldMap = oldHoldings
            .Where(h => h.CompanyName != null)
            .ToDictionary(h => h.Ticker.Trim().ToUpperInvariant());

        var newMap = newHoldings
            .Where(h => h.CompanyName != null)
            .ToDictionary(h => h.Ticker.Trim().ToUpperInvariant());

        foreach (var newItem in newMap)
        {
            var ticker = newItem.Key;
            var newHolding = newItem.Value;

            if (!oldMap.TryGetValue(ticker, out var oldHolding))
            {
                differences.NewPositions.Add(newHolding);
                continue;
            }

            long shareDiff = newHolding.Shares - oldHolding.Shares;

            if (shareDiff > 0)
            {
                differences.IncreasedPositions.Add(new HoldingChangeDTO
                {
                    CompanyName = newHolding.CompanyName,
                    Ticker = newHolding.Ticker,
                    Shares = newHolding.Shares,
                    Weight = newHolding.Weight,
                    PercentageChange = Math.Round((double)shareDiff / oldHolding.Shares * 100, 2)
                });
            }
            else if (shareDiff < 0)
            {
                differences.ReducedPositions.Add(new HoldingChangeDTO
                {
                    CompanyName = newHolding.CompanyName,
                    Ticker = newHolding.Ticker,
                    Shares = newHolding.Shares,
                    Weight = newHolding.Weight,
                    PercentageChange = Math.Round((double)(-shareDiff) / oldHolding.Shares * 100, 2)
                });
            }
        }

        return differences;
    }
}
