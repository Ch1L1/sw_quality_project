namespace DAL.Entities;

public class Dataset : BaseEntity
{
    public DateTime CreatedDate { get; set; } = DateTime.Now.ToUniversalTime();

    public ICollection<FundHolding> Holdings { get; set; } = new List<FundHolding>();
}
