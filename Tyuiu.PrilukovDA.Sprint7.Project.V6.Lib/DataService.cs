namespace Tyuiu.PrilukovDA.Sprint7.Project.V6.Lib
{
    public class DataService
    {
        // загрузка файла
        public string[,] LoadCsv(string path)
        {
            string[] lines = File.ReadAllLines(path);
            int rows = lines.Length;
            int cols = lines[0].Split(';').Length;

            string[,] table = new string[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] parts = lines[i].Trim().Split(';');
                for (int j = 0; j < cols; j++)
                {
                    table[i, j] = parts[j].Trim();
                }
            }

            return table;
        }

        // сохранение файла
        public void SaveCsv(string path, string[,] table)
        {
            int rows = table.GetLength(0);
            int cols = table.GetLength(1);

            using (StreamWriter sw = new StreamWriter(path))
            {
                for (int i = 0; i < rows; i++)
                {
                    string[] parts = new string[cols];

                    for (int j = 0; j < cols; j++)
                        parts[j] = table[i, j];

                    sw.WriteLine(string.Join(";", parts));
                }
            }
        }

        // поиск по колонке
        public string[,] Search(string[,] table, int columnIndex, string query)
        {
            List<string[]> result = new List<string[]>();

            int rows = table.GetLength(0);
            int cols = table.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                if (table[i, columnIndex].Contains(query, StringComparison.OrdinalIgnoreCase))
                {
                    string[] row = new string[cols];
                    for (int j = 0; j < cols; j++)
                        row[j] = table[i, j];

                    result.Add(row);
                }
            }

            return ListToMatrix(result);
        }

        // сортировка по колонкам
        public string[,] SortByColumn(string[,] table, int columnIndex)
        {
            int rows = table.GetLength(0);
            int cols = table.GetLength(1);

            var list = new List<string[]>();

            for (int i = 0; i < rows; i++)
            {
                string[] row = new string[cols];
                for (int j = 0; j < cols; j++)
                    row[j] = table[i, j];

                list.Add(row);
            }

            list = list
                .OrderBy(r => r[columnIndex], StringComparer.OrdinalIgnoreCase)
                .ToList();

            return ListToMatrix(list);
        }

        // подсчёт количества строк
        public int CountRows(string[,] table)
        {
            return table.GetLength(0);
        }

        // преобразование List<string[]> → string[,]
        private string[,] ListToMatrix(List<string[]> list)
        {
            int rows = list.Count;
            int cols = rows > 0 ? list[0].Length : 0;

            string[,] result = new string[rows, cols];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = list[i][j];

            return result;
        }
    }
}
