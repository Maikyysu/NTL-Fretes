using NTSoluções.Models.Geral;

namespace NTSoluções.Session;

public static class UserSession
{
    public static UserModel? CurrentUser { get; private set; }

    public static bool IsAuthenticated => CurrentUser != null;

    public static void Login(UserModel user)
    {
        CurrentUser = user;

        Properties.Settings.Default.LoggedUserId = user.Id;
        Properties.Settings.Default.LoggedUserPublicId = user.PublicId;
        Properties.Settings.Default.LoggedEnterpriseCode = user.EnterpriseCode;
        Properties.Settings.Default.LoggedEnterprisePublicId = user.EnterprisePublicId;
        Properties.Settings.Default.Save();
    }

    public static void Logout()
    {
        CurrentUser = null;

        Properties.Settings.Default.AuthToken = "";
        Properties.Settings.Default.LoggedUserId = 0;
        Properties.Settings.Default.LoggedUserPublicId = "";
        Properties.Settings.Default.LoggedEnterpriseCode = "";
        Properties.Settings.Default.LoggedEnterprisePublicId = "";
        Properties.Settings.Default.Save();
    }
}