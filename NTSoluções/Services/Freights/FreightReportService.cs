using ClosedXML.Excel;
using NTSoluções.Models.Reports;
using NTSoluções.Models.Freights;
using System.Globalization;

namespace NTSoluções.Reports.Freights
{
    public static class FreightReportService
    {
        public static void Generate(
            FreightReportModel data,
            string outputPath,
            string? templatePath = null)
        {
            templatePath ??= GetDefaultTemplatePath();

            if (!File.Exists(templatePath))
                throw new FileNotFoundException("Template do relatório não encontrado.", templatePath);

            using var workbook = new XLWorkbook(templatePath);

            var wsFreights = GetWorksheetOrFallback(workbook, "FRETES", 1);
            var wsExpenses = GetWorksheetOrFallback(workbook, "DESPESAS", 2);

            ReplaceSimpleFields(workbook, data);

            InsertFreights(wsFreights, data);
            InsertExpenses(wsExpenses, data);

            foreach (var ws in workbook.Worksheets)
            {
                ws.ColumnsUsed().AdjustToContents();

                foreach (var col in ws.ColumnsUsed())
                {
                    col.Width = Math.Max(col.Width + 3.5, 12);
                }

                foreach (var row in ws.RowsUsed())
                {
                    row.AdjustToContents();
                }
            }

            workbook.SaveAs(outputPath);
        }

        public static string GetDefaultTemplatePath()
        {
            return Path.Combine(
                AppContext.BaseDirectory,
                "Templates",
                "FreightReportTemplate.xlsx");
        }

        private static IXLWorksheet GetWorksheetOrFallback(
            XLWorkbook workbook,
            string name,
            int fallbackPosition)
        {
            var ws = workbook.Worksheets
                .FirstOrDefault(w =>
                    string.Equals(
                        w.Name,
                        name,
                        StringComparison.OrdinalIgnoreCase));

            if (ws != null)
                return ws;

            if (workbook.Worksheets.Count >= fallbackPosition)
                return workbook.Worksheet(fallbackPosition);

            throw new Exception($"A planilha '{name}' não foi encontrada no template.");
        }

        private static void ReplaceSimpleFields(
            XLWorkbook workbook,
            FreightReportModel data)
        {
            var culture = new CultureInfo("pt-BR");

            decimal profitMargin = data.TotalFreightValue > 0
                ? (data.TotalProfit / data.TotalFreightValue) * 100
                : 0;

            string profitMarginStr = profitMargin.ToString("N2", culture) + "%";

            decimal avgConsumption = data.TotalDieselLiters > 0
                ? data.TotalKmDriven / data.TotalDieselLiters
                : 0;

            string avgConsumptionStr = avgConsumption.ToString("N2", culture) + " km/L";

            int totalTrips = data.Freights?.Count ?? 0;
            string totalTripsStr = totalTrips.ToString();

            string periodStr = GetReportPeriod(data);

            var textReplacements = new Dictionary<string, string>
            {
                ["{{TRUCK_PLATE}}"] = data.TruckPlate,
                ["{{TOTAL_FREIGHTS}}"] = FormatMoney(data.TotalFreightValue),
                ["{{TOTAL_PROFIT}}"] = FormatMoney(data.TotalProfit),
                ["{{TOTAL_KM}}"] = FormatDecimal(data.TotalKmDriven),
                ["{{TOTAL_DIESEL}}"] = FormatDecimal(data.TotalDieselLiters),

                ["{{PROFIT_MARGIN}}"] = profitMarginStr,
                ["{{AVG_CONSUMPTION}}"] = avgConsumptionStr,
                ["{{REPORT_PERIOD}}"] = periodStr,
                ["{{TOTAL_TRIPS}}"] = totalTripsStr,

                ["{{TOTAL_EXPENSESNUMBER}}"] = data.TotalExpensesNumber.ToString(),
                ["{{TOTAL_EXPENSES}}"] = FormatMoney(data.TotalExpenses),
                ["{{REVENUE}}"] = FormatMoney(data.Revenue)
            };

            var numericReplacements = new Dictionary<string, decimal>
            {
                ["{{TOTAL_FREIGHTS}}"] = data.TotalFreightValue,
                ["{{TOTAL_PROFIT}}"] = data.TotalProfit,
                ["{{TOTAL_KM}}"] = data.TotalKmDriven,
                ["{{TOTAL_DIESEL}}"] = data.TotalDieselLiters,

                ["{{TOTAL_EXPENSESNUMBER}}"] = data.TotalExpensesNumber,
                ["{{TOTAL_EXPENSES}}"] = data.TotalExpenses,
                ["{{REVENUE}}"] = data.Revenue
            };

            foreach (var ws in workbook.Worksheets)
            {
                foreach (var cell in ws.CellsUsed())
                {
                    if (cell.HasFormula)
                        continue;

                    string text = cell.GetString();

                    if (string.IsNullOrWhiteSpace(text))
                        continue;

                    string trimmed = text.Trim();

                    if (numericReplacements.TryGetValue(trimmed, out var numericValue))
                    {
                        cell.Value = numericValue;

                        if (trimmed == "{{TOTAL_KM}}" ||
                            trimmed == "{{TOTAL_DIESEL}}")
                        {
                            cell.Style.NumberFormat.Format = "#,##0.00";
                        }
                        else if (trimmed == "{{TOTAL_EXPENSESNUMBER}}")
                        {
                            cell.Style.NumberFormat.Format = "#,##0";
                        }
                        else
                        {
                            cell.Style.NumberFormat.Format = "\"R$\" #,##0.00";
                        }

                        continue;
                    }

                    bool modified = false;

                    foreach (var pair in textReplacements)
                    {
                        if (text.Contains(pair.Key))
                        {
                            text = text.Replace(pair.Key, pair.Value);
                            modified = true;
                        }
                    }

                    if (modified)
                    {
                        cell.Value = text;
                    }
                }
            }
        }

        private static void InsertExpenses(
    IXLWorksheet ws,
    FreightReportModel data)
        {
            var expenses = data.Expenses ?? new List<ExpenseModel>();

            var marker = FindCell(ws, "{{EXPENSE_NUMBER}}");

            if (marker == null)
                throw new Exception("Marcador {{EXPENSE_NUMBER}} não encontrado na tabela de despesas.");

            int startRow = marker.Address.RowNumber;

            int colExpenseNumber = FindColumn(ws, "{{EXPENSE_NUMBER}}");
            int colExpenseDate = FindColumn(ws, "{{EXPENSE_DATE}}");
            int colDescription = FindColumn(ws, "{{DESCRIPTION}}");
            int colIsInstallment = FindColumn(ws, "{{IS_INSTALLMENT}}");
            int colExpenseValue = FindColumn(ws, "{{EXPENSE_VALUE}}");
            int colTotalValue = FindColumn(ws, "{{TOTAL_VALUE}}");
            int colOrigin = FindColumn(ws, "{{EXPENSE_ORIGIN}}");
            int colDestiny = FindColumn(ws, "{{EXPENSE_DESTINY}}");

            PrepareRows(ws, startRow, expenses.Count);

            if (expenses.Count == 0)
            {
                ClearMarkerRow(ws, startRow);
                return;
            }

            int row = startRow;

            foreach (var expense in expenses)
            {
                ws.Cell(row, colExpenseNumber).Value = expense.ExpenseNumber;

                if (expense.ExpenseDate.HasValue)
                {
                    ws.Cell(row, colExpenseDate).Value = expense.ExpenseDate.Value;
                    ws.Cell(row, colExpenseDate).Style.DateFormat.Format = "dd/MM/yyyy";
                }
                else
                {
                    ws.Cell(row, colExpenseDate).Value = "-";
                }

                ws.Cell(row, colDescription).Value = EmptyFallback(expense.Description, "N/A");

                ws.Cell(row, colIsInstallment).Value = expense.IsInstallment
                    ? "Sim"
                    : "Não";

                ws.Cell(row, colExpenseValue).Value = expense.ExpenseValue;
                ws.Cell(row, colExpenseValue).Style.NumberFormat.Format = "\"R$\" #,##0.00";

                ws.Cell(row, colTotalValue).Value = expense.TotalExpenseValue;
                ws.Cell(row, colTotalValue).Style.NumberFormat.Format = "\"R$\" #,##0.00";

                ws.Cell(row, colOrigin).Value = EmptyFallback(expense.Origin, "N/A");
                ws.Cell(row, colDestiny).Value = EmptyFallback(expense.Destiny, "N/A");

                row++;
            }
        }

        private static string GetReportPeriod(FreightReportModel data)
        {
            var dates = new List<DateTime>();

            if (data.Freights != null)
            {
                dates.AddRange(
                    data.Freights
                        .Select(f => f.LoadDate)
                        .Where(d => d.HasValue)
                        .Select(d => d!.Value));

                dates.AddRange(
                    data.Freights
                        .Select(f => f.UnloadDate)
                        .Where(d => d.HasValue)
                        .Select(d => d!.Value));
            }

            if (data.Expenses != null)
            {
                dates.AddRange(
                    data.Expenses
                        .Select(e => e.ExpenseDate)
                        .Where(d => d.HasValue)
                        .Select(d => d!.Value));
            }

            if (!dates.Any())
                return "N/A";

            return $"{dates.Min():dd/MM/yyyy} a {dates.Max():dd/MM/yyyy}";
        }

        private static void InsertFreights(
            IXLWorksheet ws,
            FreightReportModel data)
        {
            var freights = data.Freights;

            // O marcador principal para achar a linha inicial
            var marker = FindCell(ws, "{{TRIP_NUMBER}}");

            if (marker == null)
                throw new Exception("Marcador {{TRIP_NUMBER}} não encontrado na tabela.");

            int startRow = marker.Address.RowNumber;

            // Mapeando as colunas no Excel
            int colTrip = FindColumn(ws, "{{TRIP_NUMBER}}");
            int colDriver = FindColumn(ws, "{{DRIVER_NAME}}");
            int colRoute = FindColumn(ws, "{{ROUTE}}");
            int colCargo = FindColumn(ws, "{{CARGO}}");
            int colLoadDate = FindColumn(ws, "{{LOAD_DATE}}");
            int colUnloadDate = FindColumn(ws, "{{UNLOAD_DATE}}");
            int colFreightValue = FindColumn(ws, "{{FREIGHT_VALUE}}");
            int colComisssionValue = FindColumn(ws, "{{COMISSION_VALUE}}");
            int colScreeningValue = FindColumn(ws, "{{SCREENING_VALUE}}");
            int colArlaValue = FindColumn(ws, "{{ARLA_VALUE}}");
            int colDieselValue = FindColumn(ws, "{{DIESEL_VALUE}}");
            int colQuantityValue = FindColumn(ws, "{{QUANTITY_VALUE}}");
            int colInitialKm = FindColumn(ws, "{{INITIALKM_VALUE}}");
            int colFinalKm = FindColumn(ws, "{{FINALKM_VALUE}}");
            int colKmDriven = FindColumn(ws, "{{KM_DRIVEN}}");
            int colKmPerLiter = FindColumn(ws, "{{KM_PER_LITER}}");
            int colProfit = FindColumn(ws, "{{PROFIT}}");

            PrepareRows(ws, startRow, freights.Count);

            if (freights.Count == 0)
            {
                ClearMarkerRow(ws, startRow);
                return;
            }

            int row = startRow;

            foreach (var freight in freights)
            {
                ws.Cell(row, colTrip).Value = freight.TripNumber;

                ws.Cell(row, colDriver).Value = EmptyFallback(freight.DriverName, "N/A");

                ws.Cell(row, colRoute).Value = $"{freight.Origin} ➔ {freight.Destiny}";

                // Exemplo: "Milho (30 Tons)"
                string unitSymbol = freight.QuantityUnit == Types.FreightQuantityUnit.Tons ? "t" : "kg";
                ws.Cell(row, colCargo).Value = $"{freight.Cargo} ({freight.Quantity} {unitSymbol})";

                if (freight.LoadDate.HasValue)
                {
                    ws.Cell(row, colLoadDate).Value = freight.LoadDate.Value;
                    ws.Cell(row, colLoadDate).Style.DateFormat.Format = "dd/MM/yyyy";
                }
                else ws.Cell(row, colLoadDate).Value = "-";

                if (freight.UnloadDate.HasValue)
                {
                    ws.Cell(row, colUnloadDate).Value = freight.UnloadDate.Value;
                    ws.Cell(row, colUnloadDate).Style.DateFormat.Format = "dd/MM/yyyy";
                }
                else ws.Cell(row, colUnloadDate).Value = "-";

                ws.Cell(row, colFreightValue).Value = freight.FreightValue;
                ws.Cell(row, colFreightValue).Style.NumberFormat.Format = "\"R$\" #,##0.00";

                ws.Cell(row, colComisssionValue).Value = freight.DriverCommission;
                ws.Cell(row, colComisssionValue).Style.NumberFormat.Format = "\"R$\" #,##0.00";

                ws.Cell(row, colScreeningValue).Value = freight.ScreeningValue;
                ws.Cell(row, colScreeningValue).Style.NumberFormat.Format = "\"R$\" #,##0.00";

                ws.Cell(row, colArlaValue).Value = freight.ArlaValue;
                ws.Cell(row, colArlaValue).Style.NumberFormat.Format = "\"R$\" #,##0.00";

                ws.Cell(row, colDieselValue).Value = freight.DieselValue;
                ws.Cell(row, colDieselValue).Style.NumberFormat.Format = "\"R$\" #,##0.00";

                ws.Cell(row, colQuantityValue).Value = freight.Quantity + " " + freight.QuantityUnit;
                ws.Cell(row, colQuantityValue).Style.NumberFormat.Format = "#,##0.00";

                ws.Cell(row, colInitialKm).Value = freight.InitialKm;
                ws.Cell(row, colInitialKm).Style.NumberFormat.Format = "#,##0.00";

                ws.Cell(row, colFinalKm).Value = freight.FinalKm;
                ws.Cell(row, colFinalKm).Style.NumberFormat.Format = "#,##0.00";

                ws.Cell(row, colKmDriven).Value = freight.KmDriven;
                ws.Cell(row, colKmDriven).Style.NumberFormat.Format = "#,##0.00";

                ws.Cell(row, colKmPerLiter).Value = freight.KmPerLiter;
                ws.Cell(row, colKmPerLiter).Style.NumberFormat.Format = "#,##0.00";

                ws.Cell(row, colProfit).Value = freight.TotalProfit;
                ws.Cell(row, colProfit).Style.NumberFormat.Format = "\"R$\" #,##0.00";

                row++;
            }
        }

        private static void PrepareRows(IXLWorksheet ws, int templateRow, int itemCount)
        {
            if (itemCount <= 1) return;
            int rowsToInsert = itemCount - 1;
            ws.Row(templateRow).InsertRowsBelow(rowsToInsert);
            int lastColumn = ws.LastColumnUsed()?.ColumnNumber() ?? 1;
            var sourceRange = ws.Range(templateRow, 1, templateRow, lastColumn);
            double rowHeight = ws.Row(templateRow).Height;

            for (int row = templateRow + 1; row <= templateRow + rowsToInsert; row++)
            {
                sourceRange.CopyTo(ws.Cell(row, 1));
                ws.Row(row).Height = rowHeight;
            }
        }

        private static void ClearMarkerRow(IXLWorksheet ws, int row)
        {
            foreach (var cell in ws.Row(row).CellsUsed())
            {
                string text = cell.GetString();
                if (text.Contains("{{") && text.Contains("}}"))
                    cell.Clear(XLClearOptions.Contents);
            }
        }

        private static IXLCell? FindCell(IXLWorksheet ws, string marker)
        {
            return ws.CellsUsed()
                .FirstOrDefault(c => string.Equals(c.GetString().Trim(), marker, StringComparison.OrdinalIgnoreCase));
        }

        private static int FindColumn(IXLWorksheet ws, string marker)
        {
            var cell = FindCell(ws, marker);
            if (cell == null)
                throw new Exception($"Marcador {marker} não encontrado no template.");
            return cell.Address.ColumnNumber;
        }

        private static string EmptyFallback(string? value, string fallback)
        {
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }

        private static string FormatMoney(decimal value)
        {
            return value.ToString("C2", new CultureInfo("pt-BR"));
        }

        private static string FormatDecimal(decimal value)
        {
            return value.ToString("N2", new CultureInfo("pt-BR"));
        }
    }
}