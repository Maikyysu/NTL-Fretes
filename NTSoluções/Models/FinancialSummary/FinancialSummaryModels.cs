namespace NTSoluções.Models.FinancialSummary;

public class TruckFinancialSummaryModel
{
    public int TruckId { get; set; }
    public string TruckPublicId { get; set; } = "";
    public string TruckPlate { get; set; } = "";

    public int FreightCount { get; set; }
    public int ExpenseCount { get; set; }

    public decimal GrossFreightTotal { get; set; }
    public decimal NetFreightTotal { get; set; }
    public decimal ExpenseTotal { get; set; }
    public decimal TruckNetProfit { get; set; }
}

public class CompanyFinancialSummaryModel
{
    public int TruckCount { get; set; }
    public int FreightCount { get; set; }
    public int ExpenseCount { get; set; }

    public decimal GrossFreightTotal { get; set; }
    public decimal NetFreightTotal { get; set; }
    public decimal ExpenseTotal { get; set; }
    public decimal CompanyNetProfit { get; set; }
}