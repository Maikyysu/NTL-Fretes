using NTSoluções.Models.Freights;
using NTSoluções.Services.Api;
using NTSoluções.Types;
using System.Net.Http.Json;
using System.Text.Json;

namespace NTSoluções.Services.Freights;

internal static class FreightService
{
    public static async Task<List<FreightModel>> GetByTruckAsync(
        string truckPublicId)
    {
        var response = await ApiClient.Http.GetAsync(
            $"api/Freights/truck/{Uri.EscapeDataString(truckPublicId)}");

        await ApiClient.EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<List<FreightModel>>(
            ApiClient.JsonOptions) ?? new List<FreightModel>();
    }

    public static async Task<FreightModel> CreateAsync(
        FreightModel freight)
    {

        var request = BuildRequest(freight);

        var response = await ApiClient.Http.PostAsJsonAsync(
            "api/Freights",
            request,
            ApiClient.JsonOptions);

        await ApiClient.EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<FreightModel>(
            ApiClient.JsonOptions)
            ?? throw new Exception("A API não retornou o frete criado.");
    }

    public static async Task<FreightModel> UpdateAsync(
    FreightModel freight)
    {

        var request = BuildRequest(freight);


        var response = await ApiClient.Http.PutAsJsonAsync(
            $"api/Freights/{freight.PublicId}",
            request,
            ApiClient.JsonOptions);

        await ApiClient.EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<FreightModel>(
            ApiClient.JsonOptions)
            ?? throw new Exception("A API não retornou o frete criado.");
    }

    private static FreightSaveRequest BuildRequest(
    FreightModel freight)
    {
        return new FreightSaveRequest
        {

            PublicId = freight.PublicId,
            TruckPublicId = freight.TruckPublicId,

            TripNumber = freight.TripNumber,

            DriverName = freight.DriverName,
            Cargo = freight.Cargo,
            Origin = freight.Origin,
            Destiny = freight.Destiny,

            Quantity = freight.Quantity,
            QuantityUnit = freight.QuantityUnit,

            LoadDate = freight.LoadDate,
            UnloadDate = freight.UnloadDate,

            FreightValue = freight.FreightValue,
            DriverCommission = freight.DriverCommission,
            ScreeningValue = freight.ScreeningValue,
            ArlaValue = freight.ArlaValue,
            DieselValue = freight.DieselValue,

            DieselLiters = freight.DieselLiters,

            InitialKm = freight.InitialKm,
            FinalKm = freight.FinalKm
        };
    }

    public static async Task DeleteAsync(string publicId)
    {
        using var response = await ApiClient.Http.DeleteAsync(
            $"api/Freights/{publicId}");

        await ApiClient.EnsureSuccessAsync(response);
    }

    internal sealed class FreightSaveRequest
    {
        public string PublicId { get; set; } = "";
        public string TruckPublicId { get; set; } = "";
        public int TripNumber { get; set; }

        public string DriverName { get; set; } = "";
        public string Cargo { get; set; } = "";
        public string Origin { get; set; } = "";
        public string Destiny { get; set; } = "";

        public decimal Quantity { get; set; }
        public FreightQuantityUnit QuantityUnit { get; set; } = FreightQuantityUnit.Tons;

        public DateTime? LoadDate { get; set; }
        public DateTime? UnloadDate { get; set; }

        public decimal FreightValue { get; set; }
        public decimal DriverCommission { get; set; }
        public decimal ScreeningValue { get; set; }
        public decimal ArlaValue { get; set; }
        public decimal DieselValue { get; set; }

        public decimal DieselLiters { get; set; }

        public decimal InitialKm { get; set; }
        public decimal FinalKm { get; set; }

    }
}