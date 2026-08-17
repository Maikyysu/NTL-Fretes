using NTSoluções.Session;
using NTSoluções.Types;
using NTSoluções.Services.Api;
using System.Net;
using System.Net.Http.Json;
using NTSoluções.Models.Geral;


namespace NTSoluções.Services.Auth;

internal static class AuthService
{
    public static async Task<UserModel?> LoginAsync(
        string enterprise,
        string username,
        string password)
    {
        try
        {
            var dto = new LoginRequest
            {
                Enterprise = enterprise,
                Username = username,
                Password = password
            };

            var response = await ApiClient.Http.PostAsJsonAsync(
                "api/Auth/login",
                dto);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
                return null;

            await EnsureSuccess(response, "Erro ao fazer login.");

            var result = await response.Content.ReadFromJsonAsync<AuthResponse>(
                JsonOptions.Default);

            if (result == null || string.IsNullOrWhiteSpace(result.Token))
                throw new Exception("A API não retornou um token válido.");

            ApiClient.SetBearerToken(result.Token);

            Properties.Settings.Default.AuthToken = result.Token;
            Properties.Settings.Default.LoggedUserId = result.User.Id;
            Properties.Settings.Default.LoggedUserPublicId = result.User.PublicId;
            Properties.Settings.Default.LoggedEnterpriseCode = result.User.EnterpriseCode;
            Properties.Settings.Default.LoggedEnterprisePublicId = result.User.EnterprisePublicId;
            Properties.Settings.Default.Save();

            UserSession.Login(result.User);

            return result.User;
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"""
            Não foi possível conectar com a API do sistema.

            Verifique se a API está online e se a URL está correta:
            {ApiClient.Http.BaseAddress}

            Detalhes:
            {ex.Message}
            """, ex);
        }
    }

    public static async Task<UserModel> RegisterAsync(
        string enterprisePublicId,
        string username,
        string password,
        UserRole role)
    {
        var dto = new RegisterRequest
        {
            EnterprisePublicId = enterprisePublicId,
            Username = username,
            Password = password,
            Role = role,
            Theme = ThemeMode.Light
        };

        var response = await ApiClient.Http.PostAsJsonAsync(
            "api/Auth/register",
            dto);

        await EnsureSuccess(response, "Erro ao cadastrar usuário.");

        var result = await response.Content.ReadFromJsonAsync<AuthResponse>(
            JsonOptions.Default);

        if (result == null || string.IsNullOrWhiteSpace(result.Token))
            throw new Exception("A API não retornou um token válido.");

        ApiClient.SetBearerToken(result.Token);

        Properties.Settings.Default.AuthToken = result.Token;
        Properties.Settings.Default.LoggedUserId = result.User.Id;
        Properties.Settings.Default.LoggedUserPublicId = result.User.PublicId;
        Properties.Settings.Default.LoggedEnterpriseCode = result.User.EnterpriseCode;
        Properties.Settings.Default.LoggedEnterprisePublicId = result.User.EnterprisePublicId;
        Properties.Settings.Default.Save();

        UserSession.Login(result.User);

        return result.User;
    }

    public static async Task<UserModel?> GetCurrentUserAsync()
    {
        var token = Properties.Settings.Default.AuthToken;

        if (string.IsNullOrWhiteSpace(token))
            return null;

        ApiClient.SetBearerToken(token);

        var response = await ApiClient.Http.GetAsync("api/Auth/me");

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            Logout();
            return null;
        }

        await EnsureSuccess(response, "Erro ao restaurar sessão.");

        var user = await response.Content.ReadFromJsonAsync<UserModel>(
            JsonOptions.Default);

        if (user != null)
            UserSession.Login(user);

        return user;
    }

    public static void Logout()
    {
        ApiClient.ClearBearerToken();

        Properties.Settings.Default.AuthToken = "";
        Properties.Settings.Default.LoggedUserId = 0;
        Properties.Settings.Default.LoggedUserPublicId = "";
        Properties.Settings.Default.LoggedEnterpriseCode = "";
        Properties.Settings.Default.LoggedEnterprisePublicId = "";
        Properties.Settings.Default.Save();

        UserSession.Logout();
    }

    private static async Task EnsureSuccess(
        HttpResponseMessage response,
        string defaultMessage)
    {
        if (response.IsSuccessStatusCode)
            return;

        var body = await response.Content.ReadAsStringAsync();

        try
        {
            var apiError = System.Text.Json.JsonSerializer.Deserialize<ApiErrorResponse>(
                body,
                JsonOptions.Default);

            if (apiError != null &&
                !string.IsNullOrWhiteSpace(apiError.Message))
            {
                throw new Exception(apiError.Message);
            }
        }
        catch (System.Text.Json.JsonException)
        {
            // Corpo não era JSON padronizado.
        }

        throw new Exception($"""
        {defaultMessage}

        Status: {(int)response.StatusCode} - {response.StatusCode}
        Retorno da API:
        {body}
        """);
    }

    private class LoginRequest
    {
        public string Enterprise { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }

    private class RegisterRequest
    {
        public string EnterprisePublicId { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public UserRole Role { get; set; }
        public ThemeMode Theme { get; set; }
    }

    private class AuthResponse
    {
        public string Token { get; set; } = "";
        public DateTime ExpiresAt { get; set; }
        public UserModel User { get; set; } = new();
    }

    private class ApiErrorResponse
    {
        public string Code { get; set; } = "";
        public string Message { get; set; } = "";
        public string? Details { get; set; }
    }
}