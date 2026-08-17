using NTSoluções.Types;

namespace NTSoluções.Models.Geral;

public class UserModel
{
    public int Id { get; set; }
    public string PublicId { get; set; } = "";

    public int EnterpriseId { get; set; }
    public string EnterprisePublicId { get; set; } = "";
    public string EnterpriseCode { get; set; } = "";
    public string EnterpriseName { get; set; } = "";

    public string Username { get; set; } = "";

    public UserRole Role { get; set; }
    public ThemeMode Theme { get; set; } = ThemeMode.Light;
}