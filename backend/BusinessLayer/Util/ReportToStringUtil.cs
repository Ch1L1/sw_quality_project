using BusinessLayer.Models;
using BusinessLayer.Util.Interfaces;

namespace BusinessLayer.Util;

public class ReportToStringUtil : IReportFormatter
{
    public string Format(DifferenceDTO? difference, string recipient)
    {
        if (difference == null)
        {
            return "No difference data to show";
        }

        var newPositions = difference.NewPositions
            .Select(h => $"- {h.CompanyName}, {h.Ticker}, {h.Shares} shares, {h.Weight:P2}")
            .ToList();

        var increasedPositions = difference.IncreasedPositions
            .Select(h => $"- {h.CompanyName}, {h.Ticker}, {h.Shares} shares (▲ {h.PercentageChange:P1}), {h.Weight:P2}")
            .ToList();

        var reducedPositions = difference.ReducedPositions
            .Select(h => $"- {h.CompanyName}, {h.Ticker}, {h.Shares} shares (▼ {h.PercentageChange:P1}), {h.Weight:P2}")
            .ToList();

        return $"""
                Weekly Stock Report for {recipient}

                New positions:
                {string.Join(Environment.NewLine, newPositions)}

                Increased positions:
                {string.Join(Environment.NewLine, increasedPositions)}

                Reduced positions:
                {string.Join(Environment.NewLine, reducedPositions)}
                """;
    }
}