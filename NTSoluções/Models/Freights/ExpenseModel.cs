using NTSoluções.Types;
using System;
using System.Collections.Generic;
using System.Text;

namespace NTSoluções.Models.Freights;

public class ExpenseModel
{
    public int Id { get; set; }
    public string PublicId { get; set; } = "";

    public int TruckId { get; set; }
    public string TruckPublicId { get; set; } = "";
    public string TruckPlate { get; set; } = "";

    // Campos da tabela
    public int ExpenseNumber { get; set; }
    public string Description { get; set; } = "";
    public string Origin { get; set; } = "";
    public string Destiny { get; set; } = "";
    public bool IsInstallment { get; set; }
    public DateTime? ExpenseDate { get; set; }
    public decimal ExpenseValue { get; set; }
    public decimal TotalExpenseValue { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
