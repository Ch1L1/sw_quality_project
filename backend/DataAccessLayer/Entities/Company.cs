namespace DAL.Entities;

public class Company : BaseEntity
{
    public required string Name { get; set; }

    public required string Ticker { get; set; }
}
