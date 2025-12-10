namespace BusinessLayer.Models;

public class DatasetDTO
{
    public Guid Id { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now.ToUniversalTime();

    public ICollection<HoldingDTO> Holdings { get; set; } = new List<HoldingDTO>();
}