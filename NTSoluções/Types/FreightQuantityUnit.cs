using System.ComponentModel;

namespace NTSoluções.Types;

public enum FreightQuantityUnit
{
    [Description("t")]
    Tons = 0,

    [Description("Kg")]
    Kilograms = 1,

    [Description ("L")]
    Liters = 2
}