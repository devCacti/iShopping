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

        /// <summary>
        /// Evento do onlick do botão de exportação, que inicia o processo de exportação das compras fechadas para um arquivo CSV. Este método exibe uma caixa de diálogo para o utilizador escolher o local e nome do arquivo CSV, e em seguida chama o método Export para realizar a exportação dos dados. Se ocorrer algum erro durante o processo, uma mensagem de erro será exibida ao utilizador.
        /// </summary>
        /// <param name="user"> O utilizador para o qual se pretende exportar as compras fechadas. O método irá filtrar as compras para incluir apenas aquelas que foram fechadas por este utilizador específico. </param>

        public async Task ExportButton_Click(User user)
        {
            using SaveFileDialog dialog = new()
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                Title = "Exportar Compras para CSV",
                FileName = $"compras_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
                CreatePrompt = true
            };

            // Se a resposta do user não for OK, o utilizador não quer exportar
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                // Exportar as informações relacionadas com o User dado
                await Export(user, dialog.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocorreu um erro ao exportar as compras: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Exportação de todas as compras fechadas por um utilizador específico para um arquivo CSV</summary>
        /// <param name="user">O utilizador que se pretende obter os valores.</param>
        /// <param name = "filePath">O caminho completo do arquivo onde os dados CSV devem ser escritos.O arquivo será criado ou sobrescrito se já existir. O conteúdo do arquivo seguirá o formato CSV, com um cabeçalho e linhas correspondentes a cada item de compra. </param>
        /// <returns></returns>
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

        /// <summary>Dado um conjunto de linhas formatadas para exportação, escreve os dados num arquivo CSV no path especificado.</summary>
        /// <param name="rows">Uma lista de objetos <see cref="CsvExportRow"/>, onde cada objeto contém informações sobre a compra, o item, se é planeado ou não, as quantidades previstas e adquiridas, e o preço unitário. Esta estrutura facilita a escrita dos dados no formato CSV posteriormente.</param>
        /// <param name="filePath">O caminho completo do arquivo onde os dados CSV devem ser escritos. O arquivo será criado ou sobrescrito se já existir. O conteúdo do arquivo seguirá o formato CSV, com um cabeçalho e linhas correspondentes a cada item de compra. </param>
        private static void WriteRowsToFile(List<CsvExportRow> rows, string filePath)
        {
            // O StringBuilder é utilizado para construir o conteúdo do CSV de forma eficiente, especialmente quando se tem um grande número de linhas para escrever.
            // Permite concatenar strings de forma otimizada, evitando a criação de múltiplas instâncias de string na memória
            StringBuilder sb = new();

            // Inicializa os headers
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

            // Adiciona os headers ao StringBuilder com o método joing das strings
            // Vai adicionar strings em que cada header é separado por um ponto e vírgula, desta maneira não é necessário adicionar condições
            sb.AppendLine(string.Join(";", headers));
            
            // Para cada linha de dados, formata os valores de acordo com as regras do formato CSV e adiciona ao StringBuilder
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

            // Função localizada apenas para lidar com a formação muito específica dos valores de CSV
            static string Escape(string value)
            {
                // Se um valor contém [;] ou ["], este deve ser envolvido por aspas duplas, e as aspas duplas dentro do valor devem ser escapadas com outra aspas dupla [""], conforme as regras do formato CSV. 

                if (value.Contains(';') || value.Contains('"'))
                    return $"\"{value.Replace("\"", "\"\"")}\"";

                return value;
            }
        }

        /// <summary>Dada uma lista de compras, mapeia os dados para um formato adequado para exportação em CSV. Cada linha do CSV representará um item (planeado ou não planeado) de uma lista de compras fechada.</summary>
        /// <param name="shoppingLists"></param>
        /// <returns>Uma lista de objetos <see cref="CsvExportRow"/>, onde cada objeto contém informações sobre a compra, o item, se é planeado ou não, as quantidades previstas e adquiridas, e o preço unitário. Esta estrutura facilita a escrita dos dados no formato CSV posteriormente.</returns>
        private static async Task<List<CsvExportRow>> MapToCsvRows(List<ShoppingList> shoppingLists)
        {
            List<CsvExportRow> rows = new();

            // Para cada lista de compras
            foreach (ShoppingList list in shoppingLists)
            {
                // Apenas listas que estejam fechadas
                if (!list.IsClosed)
                    continue;

                // Para cada Item planeado da lista de compras
                // Adiciona o record com esses dados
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

                // Para cada Item não planeado da lista de compras
                // Adiciona o record com esses dados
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


        // Sendo que este elemento apenas serve para mapear dados, podemos usar um record em vez de uma classe tradicional.
        /// <summary>
        /// Representa uma linha de dados formatada para exportação em CSV. Cada instância deste record contém informações sobre uma compra específica, incluindo o nome da compra, datas de criação e fechamento, nome do produto, se o item é planeado ou não, quantidades previstas e adquiridas, e o preço unitário. Esta estrutura é usada para organizar os dados de forma que possam ser facilmente convertidos para o formato CSV posteriormente.
        /// </summary>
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