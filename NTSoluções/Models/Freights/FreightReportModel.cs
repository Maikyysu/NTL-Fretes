using NTSoluções.Models.Freights;

namespace NTSoluções.Models.Reports;

public class FreightReportModel
{
    public string TruckPlate { get; set; } = "";

    public List<FreightModel> Freights { get; set; } = new();
    public List<ExpenseModel> Expenses { get; set; } = new();

    public decimal TotalFreightValue =>
        Freights.Sum(x => x.FreightValue);

    public decimal TotalProfit =>
        Freights.Sum(x => x.TotalProfit);

    public decimal TotalKmDriven =>
        Freights.Sum(x => x.KmDriven);

    public decimal TotalDieselLiters =>
        Freights.Sum(x => x.DieselLiters);

    public int TotalExpensesNumber =>
        Expenses.Count;

    public decimal TotalExpenses =>
        Expenses.Sum(x => x.TotalExpenseValue);

    public decimal Revenue =>
        TotalProfit - TotalExpenses;
}