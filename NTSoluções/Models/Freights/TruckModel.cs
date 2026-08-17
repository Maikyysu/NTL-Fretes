namespace NTSoluções.Models.Freights;

public class TruckModel
{
    public int Id { get; set; }
    public string PublicId { get; set; } = "";

    public int EnterpriseId { get; set; }

    public string Plate { get; set; } = "";
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
    public string Color { get; set; } = "";

    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}