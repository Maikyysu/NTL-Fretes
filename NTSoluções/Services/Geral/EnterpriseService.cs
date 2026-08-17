using NTSoluções.Models.Geral;
using NTSoluções.Services.Api;
using System.Net;
using System.Net.Http.Json;

namespace NTSoluções.Services.Geral;

internal static class EnterpriseService
{
    public static async Task<List<EnterpriseModel>> GetAllAsync()
    {
        var response = await ApiClient.Http.GetAsync("api/Enterprise");

        await ApiClient.EnsureSuccessAsync(response);

        var enterprises = await response.Content
            .ReadFromJsonAsync<List<EnterpriseModel>>(
                ApiClient.JsonOptions);

        return enterprises ?? new List<EnterpriseModel>();
    }

    public static async Task<EnterpriseModel?> GetByPublicIdAsync(
        string publicId)
    {
        if (string.IsNullOrWhiteSpace(publicId))
            return null;

        var response = await ApiClient.Http.GetAsync(
            $"api/Enterprise/{Uri.EscapeDataString(publicId)}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await ApiClient.EnsureSuccessAsync(response);

        return await response.Content
            .ReadFromJsonAsync<EnterpriseModel>(
                ApiClient.JsonOptions);
    }

    public static async Task<EnterpriseModel> SaveAsync(
        EnterpriseModel model)
    {
        var request = new EnterpriseSaveRequest
        {
            Id = model.Id,
            PublicId = model.PublicId,
            Code = model.Code,
            Name = model.Name,
            Email = model.Email,
            Contact = model.Contact,
            Owner = model.Owner,
            Address = model.Address
        };

        var response = await ApiClient.Http.PostAsJsonAsync(
            "api/Enterprise",
            request,
            ApiClient.JsonOptions);

        await ApiClient.EnsureSuccessAsync(response);

        var saved = await response.Content
            .ReadFromJsonAsync<EnterpriseModel>(
                ApiClient.JsonOptions);

        if (saved == null)
            throw new Exception("A API não retornou os dados da empresa salva.");

        model.Id = saved.Id;
        model.PublicId = saved.PublicId;
        model.Code = saved.Code;
        model.Name = saved.Name;
        model.Email = saved.Email;
        model.Contact = saved.Contact;
        model.Owner = saved.Owner;
        model.Address = saved.Address;
        model.UpdatedAtUtc = saved.UpdatedAtUtc;

        return model;
    }

    public static async Task<EnterpriseModel> CreateAsync(
        string code,
        string name,
        string email = "",
        string contact = "",
        string owner = "",
        string address = "")
    {
        var model = new EnterpriseModel
        {
            Code = code,
            Name = name,
            Email = email,
            Contact = contact,
            Owner = owner,
            Address = address
        };

        return await SaveAsync(model);
    }

    public static async Task<bool> DeleteAsync(string publicId)
    {
        if (string.IsNullOrWhiteSpace(publicId))
            return false;

        var response = await ApiClient.Http.DeleteAsync(
            $"api/Enterprise/{Uri.EscapeDataString(publicId)}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return false;

        await ApiClient.EnsureSuccessAsync(response);

        return true;
    }

    private sealed class EnterpriseSaveRequest
    {
        public int Id { get; set; }
        public string PublicId { get; set; } = "";

        public string Code { get; set; } = "";
        public string Name { get; set; } = "";

        public string Email { get; set; } = "";
        public string Contact { get; set; } = "";
        public string Owner { get; set; } = "";
        public string Address { get; set; } = "";
    }
}