using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities;

public class FundHolding : BaseEntity
{
    public int Shares { get; set; }
    public double Weight { get; set; }

    public Guid? DatasetId { get; set; }

    [ForeignKey(nameof(DatasetId))]
    public Dataset? Dataset { get; set; }

    public Guid CompanyId { get; set; }

    [ForeignKey(nameof(CompanyId))]
    public Company? Company { get; set; }
}
