namespace BusinessLayer.Models;

public class HoldingDTO
{
    public string CompanyName { get; set; }
    public string Ticker { get; set; }
    public long Shares { get; set; }
    public double Weight { get; set; }
}
