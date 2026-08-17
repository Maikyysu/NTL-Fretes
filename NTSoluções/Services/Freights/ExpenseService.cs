using NTSoluções.Models.Freights;
using NTSoluções.Services.Api;
using System.Net.Http.Json;

namespace NTSoluções.Services.Expenses;

internal static class ExpenseService
{
    public static async Task<List<ExpenseModel>> GetByTruckAsync(
        string truckPublicId)
    {
        var response = await ApiClient.Http.GetAsync(
            $"api/Expenses/truck/{Uri.EscapeDataString(truckPublicId)}");

        await ApiClient.EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<List<ExpenseModel>>(
            ApiClient.JsonOptions) ?? new List<ExpenseModel>();
    }

    public static async Task<ExpenseModel> CreateAsync(
        ExpenseModel expense)
    {
        var request = BuildRequest(expense);

        var response = await ApiClient.Http.PostAsJsonAsync(
            "api/Expenses",
            request,
            ApiClient.JsonOptions);

        await ApiClient.EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<ExpenseModel>(
            ApiClient.JsonOptions)
            ?? throw new Exception("A API não retornou a despesa criada.");
    }

    public static async Task<ExpenseModel> UpdateAsync(
        ExpenseModel expense)
    {
        var request = BuildRequest(expense);

        var response = await ApiClient.Http.PutAsJsonAsync(
            $"api/Expenses/{expense.PublicId}",
            request,
            ApiClient.JsonOptions);

        await ApiClient.EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<ExpenseModel>(
            ApiClient.JsonOptions)
            ?? throw new Exception("A API não retornou a despesa atualizada.");
    }

    public static async Task DeleteAsync(string publicId)
    {
        using var response = await ApiClient.Http.DeleteAsync(
            $"api/Expenses/{publicId}");

        await ApiClient.EnsureSuccessAsync(response);
    }

    private static ExpenseSaveRequest BuildRequest(
        ExpenseModel expense)
    {
        return new ExpenseSaveRequest
        {
            TruckPublicId = expense.TruckPublicId,

            ExpenseNumber = expense.ExpenseNumber,

            Description = expense.Description,
            Origin = expense.Origin,
            Destiny = expense.Destiny,

            IsInstallment = expense.IsInstallment,
            ExpenseDate = expense.ExpenseDate,

            ExpenseValue = expense.ExpenseValue,
            TotalExpenseValue = expense.TotalExpenseValue
        };
    }

    internal sealed class ExpenseSaveRequest
    {
        public string TruckPublicId { get; set; } = "";

        public int ExpenseNumber { get; set; }

        public string Description { get; set; } = "";
        public string Origin { get; set; } = "";
        public string Destiny { get; set; } = "";

        public bool IsInstallment { get; set; }

        public DateTime? ExpenseDate { get; set; }

        public decimal ExpenseValue { get; set; }
        public decimal TotalExpenseValue { get; set; }
    }
}