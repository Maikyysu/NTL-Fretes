using NTSoluções.Models.Geral;
using NTSoluções.Services.Api;
using NTSoluções.Types;
using System.Net;
using System.Net.Http.Json;

namespace NTSoluções.Services.Geral;

internal static class UserService
{
    public static async Task<List<UserModel>> GetAllUsersAsync()
    {
        var response = await ApiClient.Http.GetAsync("api/Users");

        await ApiClient.EnsureSuccessAsync(response);

        var users = await response.Content
            .ReadFromJsonAsync<List<UserModel>>(
                ApiClient.JsonOptions);

        return users ?? new List<UserModel>();
    }

    public static async Task<UserModel?> GetByPublicIdAsync(
        string publicId)
    {
        if (string.IsNullOrWhiteSpace(publicId))
            return null;

        var response = await ApiClient.Http.GetAsync(
            $"api/Users/{Uri.EscapeDataString(publicId)}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await ApiClient.EnsureSuccessAsync(response);

        return await response.Content
            .ReadFromJsonAsync<UserModel>(
                ApiClient.JsonOptions);
    }

    public static async Task<UserModel> CreateAsync(
        string enterprisePublicId,
        string username,
        string password,
        UserRole role,
        ThemeMode theme = ThemeMode.Light)
    {
        var request = new UserCreateRequest
        {
            EnterprisePublicId = enterprisePublicId,
            Username = username,
            Password = password,
            Role = role,
            Theme = theme
        };

        var response = await ApiClient.Http.PostAsJsonAsync(
            "api/Users",
            request,
            ApiClient.JsonOptions);

        await ApiClient.EnsureSuccessAsync(response);

        var user = await response.Content
            .ReadFromJsonAsync<UserModel>(
                ApiClient.JsonOptions);

        if (user == null)
            throw new Exception("A API não retornou os dados do usuário criado.");

        return user;
    }

    public static async Task<bool> DeleteAsync(string publicId)
    {
        if (string.IsNullOrWhiteSpace(publicId))
            return false;

        var response = await ApiClient.Http.DeleteAsync(
            $"api/Users/{Uri.EscapeDataString(publicId)}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return false;

        await ApiClient.EnsureSuccessAsync(response);

        return true;
    }

    private sealed class UserCreateRequest
    {
        public string EnterprisePublicId { get; set; } = "";

        public string Username { get; set; } = "";
        public string Password { get; set; } = "";

        public UserRole Role { get; set; } = UserRole.User;
        public ThemeMode Theme { get; set; } = ThemeMode.Light;
    }
}