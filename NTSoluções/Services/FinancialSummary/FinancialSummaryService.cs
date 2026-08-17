using NTSoluções.Models.FinancialSummary;
using NTSoluções.Services.Api;
using System.Net.Http.Json;

namespace NTSoluções.Services.FinancialSummary;

internal static class FinancialSummaryService
{
    public static async Task<List<TruckFinancialSummaryModel>> GetTruckSummariesAsync()
    {
        var response = await ApiClient.Http.GetAsync(
            "api/FinancialSummary/trucks");

        await ApiClient.EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<List<TruckFinancialSummaryModel>>(
            ApiClient.JsonOptions) ?? new List<TruckFinancialSummaryModel>();
    }

    public static async Task<TruckFinancialSummaryModel?> GetTruckSummaryAsync(
        string truckPublicId)
    {
        var response = await ApiClient.Http.GetAsync(
            $"api/FinancialSummary/trucks/{Uri.EscapeDataString(truckPublicId)}");

        await ApiClient.EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<TruckFinancialSummaryModel>(
            ApiClient.JsonOptions);
    }

    public static async Task<CompanyFinancialSummaryModel> GetCompanySummaryAsync()
    {
        var response = await ApiClient.Http.GetAsync(
            "api/FinancialSummary/company");

        await ApiClient.EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<CompanyFinancialSummaryModel>(
            ApiClient.JsonOptions)
            ?? throw new Exception("A API não retornou o resumo financeiro da empresa.");
    }
}