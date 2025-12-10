namespace BusinessLayer.Models;

public class DifferenceDTO
{
    public List<HoldingDTO> NewPositions { get; set; } = new();
    public List<HoldingChangeDTO> IncreasedPositions { get; set; } = new();
    public List<HoldingChangeDTO> ReducedPositions { get; set; } = new();
}
