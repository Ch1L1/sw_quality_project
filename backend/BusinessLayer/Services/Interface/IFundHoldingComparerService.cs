using BusinessLayer.Models;
using DAL.Entities;

namespace BusinessLayer.Services.Interface;

public interface IFundHoldingComparerService
{
    DifferenceDTO Compare(List<HoldingDTO> oldHoldings, List<HoldingDTO> newHoldings);
}
