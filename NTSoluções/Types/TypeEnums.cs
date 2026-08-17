using System;
using System.Collections.Generic;
using System.ComponentModel;

public enum DeadlineUnit
{
    Days = 0,
    Months = 1,
    Years = 2
}

public enum FinancialEntryType
{
    Payment = 1,
    Negotiation = 2
}

public enum ThemeMode
{
    [Description("Claro")]
    Light = 0,

    [Description("Escuro")]
    Dark = 1
}

public enum PaymentMethod
{
    [Description("Dinheiro em especie")]
    Cash = 0,

    [Description("Pix")]
    Pix = 1,

    [Description("Transferência")]
    BankTransfer = 2,
}

public enum PixKeyType
{
    Email = 0,
    Phone = 1,
    CPF = 2
}

public enum TimeEntryType
{
    Absence = 0,
    HalfDay = 1,
    FullDay = 2,
    CustomHours = 3
}

public enum BillDueStatus
{
    [Description("Não atrasada")]
    NotDue = 0,

    [Description("Vencimento hoje")]
    DueToday = 1,

    [Description("Vencida")]
    Overdue = 2,

    [Description("Acerto")]
    Settlement = 3,

    [Description("Pago")]
    Paid = 4,
}

public enum BillType
{
    [Description("Boleto")]
    Bankslip = 0,

    [Description("Fatura de cartão")]
    CreditCardBill = 1,

    [Description("Acerto")]
    Settlement = 2,

    [Description("Imposto")]
    Tax = 3,

    [Description("Dinheiro, Pix ou Débito")]
    CashPixorDebit = 4,

    [Description("Mensalidade")]
    MonthlyFee = 5,
}

public enum PayerStatus
{
    [Description("Não Pagou")]
    NotPaid = 0,

    [Description("Pagou tudo")]
    Paid = 1,

    [Description("Pagou mais")]
    Overpaid = 2,
}

public enum MovementType
{
    [Description("Entrada")]
    IN = 0,      // entrada no estoque (compra)

    [Description("Saída")]
    OUT = 1,     // envio para obra

    [Description("Uso")]
    USE = 2,     // consumo na obra

    [Description("Devolução")]
    RETURN = 3   // devolução ao estoque
}



