using iShopping.Controllers;
using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;

namespace iShopping
{
    public class CsvExporter(ShoppingListController shoppingListController)
    {
        private readonly ShoppingListController _shoppingListController = shoppingListController;

        public async Task ExportButton_Click(User user)
        {
            using SaveFileDialog dialog = new()
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                Title = "Exportar Compras para CSV",
                FileName = $"compras_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
                CreatePrompt = true
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                await Export(user, dialog.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocorreu um erro ao exportar as compras: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public async Task Export(User user, string filePath)
        {
            List<ShoppingList> shoppingLists = await _shoppingListController
                .QueryClosed()
                .Where(list => list.ClosedBy == user)
                .Include(s => s.PlannedItems).ThenInclude(p => p.Product)
                .Include(s => s.UnplannedItems).ThenInclude(u => u.Product)
                .ToListAsync();

            WriteRowsToFile(await MapToCsvRows(shoppingLists), filePath);
        }

        private static void WriteRowsToFile(List<CsvExportRow> rows, string filePath)
        {
            StringBuilder sb = new();

            string[] headers = [
                "Nome Compra",
                "Data Criação",
                "Data Fechada",
                "Nome Artigo",
                "Artigo Previsto",
                "Artigo Não Previsto",
                "Quantidade Prevista",
                "Quantidade Adquirida",
                "Preco Unitário"
            ];

            sb.AppendLine(string.Join(";", headers));

            foreach (CsvExportRow row in rows)
            {
                sb.AppendLine(string.Join(";", [
                    Escape(row.PurchaseName),
                    row.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                    row.ClosedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                    Escape(row.ProductName),
                    row.IsPlanned ? "true" : "false",
                    row.IsPlanned ? "false" : "true",
                    row.PredictedQuantity.ToString(CultureInfo.InvariantCulture),
                    row.ActualQuantity.ToString(CultureInfo.InvariantCulture),
                    row.UnitPrice.ToString(CultureInfo.InvariantCulture)
                ]));
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);

            static string Escape(string value)
            {
                // if value contains ; or " wrap it in quotes.

                if (value.Contains(';') || value.Contains('"'))
                    return $"\"{value.Replace("\"", "\"\"")}\"";

                return value;
            }
        }

        private static async Task<List<CsvExportRow>> MapToCsvRows(List<ShoppingList> shoppingLists)
        {
            List<CsvExportRow> rows = new();

            foreach (ShoppingList list in shoppingLists)
            {
                // Only process closed lists, as open lists may have incomplete data.
                if (!list.IsClosed)
                    continue;

                foreach (PlannedItem item in list.PlannedItems ?? [])
                {
                    CsvExportRow row = new()
                    {
                        PurchaseName = list.Name,
                        CreatedAt = list.CreatedAt,
                        ClosedAt = list.ClosedAt!.Value, // This is safe because since only process closed lists.
                        ProductName = item.Product.Name,
                        IsPlanned = true,
                        PredictedQuantity = item.PlannedQuantity,
                        ActualQuantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                    };

                    rows.Add(row);
                }

                foreach (UnplannedItem item in list.UnplannedItems ?? [])
                {
                    CsvExportRow row = new()
                    {
                        PurchaseName = list.Name,
                        CreatedAt = list.CreatedAt,
                        ClosedAt = list.ClosedAt!.Value, // This is safe because since only process closed lists.
                        ProductName = item.Product.Name,
                        IsPlanned = false,
                        PredictedQuantity = 0, // Unplanned items have no predicted quantity.
                        ActualQuantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                    };

                    rows.Add(row);
                }
            }

            return rows;
        }

        private record CsvExportRow
        {
            public required string PurchaseName;

            public required DateTime CreatedAt;

            public required DateTime ClosedAt;

            public required string ProductName;

            public required bool IsPlanned;

            public required decimal PredictedQuantity;

            public required decimal ActualQuantity;

            public required decimal UnitPrice;
        }
    }
}