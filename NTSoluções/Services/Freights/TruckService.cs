using NTSoluções.Models.Freights;
using NTSoluções.Services.Api;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;

namespace NTSoluções.Services.Freights;

internal static class TruckService
{
    public static async Task<List<TruckModel>> GetAllAsync()
    {
        var response = await ApiClient.Http.GetAsync("api/Trucks");

        await ApiClient.EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<List<TruckModel>>(
            ApiClient.JsonOptions) ?? new List<TruckModel>();
    }

    public static async Task<TruckModel> CreateAsync(TruckModel truck)
    {
        var request = new TruckSaveRequest
        {
            Plate = truck.Plate,
            Brand = truck.Brand,
            Model = truck.Model,
            Color = truck.Color
        };

        var response = await ApiClient.Http.PostAsJsonAsync(
            "api/Trucks",
            request,
            ApiClient.JsonOptions);

        await ApiClient.EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<TruckModel>(
            ApiClient.JsonOptions)
            ?? throw new Exception("A API não retornou o caminhão criado.");
    }

    public static async Task<TruckModel> UpdateAsync(TruckModel truck)
    {
        var request = new TruckSaveRequest
        {
            Plate = truck.Plate,
            Brand = truck.Brand,
            Model = truck.Model,
            Color = truck.Color
        };

        var response = await ApiClient.Http.PutAsJsonAsync(
            $"api/Trucks/{truck.PublicId}",
            request,
            ApiClient.JsonOptions);

        await ApiClient.EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<TruckModel>(
            ApiClient.JsonOptions)
            ?? throw new Exception("A API não retornou o caminhão criado.");
    }

    public static async Task DeleteAsync(string publicId)
    {
        using var response = await ApiClient.Http.DeleteAsync(
            $"api/Trucks/{publicId}");

        await ApiClient.EnsureSuccessAsync(response);
    }

    private sealed class TruckSaveRequest
    {
        public string Plate { get; set; } = "";
        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";
        public string Color { get; set; } = "";
    }
}