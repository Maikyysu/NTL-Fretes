namespace NTSoluções.Models.Geral;

public class EnterpriseModel
{
    public int Id { get; set; }
    public string PublicId { get; set; } = "";

    public string Code { get; set; } = "";
    public string Name { get; set; } = "";

    public string Email { get; set; } = "";
    public string Contact { get; set; } = "";
    public string Owner { get; set; } = "";
    public string Address { get; set; } = "";

    public DateTime UpdatedAtUtc { get; set; }
}