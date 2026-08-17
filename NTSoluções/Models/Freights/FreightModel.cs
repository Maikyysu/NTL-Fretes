using NTSoluções.Types;

namespace NTSoluções.Models.Freights;

public class FreightModel
{
    public int Id { get; set; }
    public string PublicId { get; set; } = "";

    public int TruckId { get; set; }
    public string TruckPublicId { get; set; } = "";
    public string TruckPlate { get; set; } = "";

    public int TripNumber { get; set; }

    public string DriverName { get; set; } = "";
    public string Cargo { get; set; } = "";
    public string Origin { get; set; } = "";
    public string Destiny { get; set; } = "";

    public decimal Quantity { get; set; }
    public FreightQuantityUnit QuantityUnit { get; set; }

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

    public decimal KmDriven { get; set; }
    public decimal KmPerLiter { get; set; }
    public decimal TotalProfit { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}