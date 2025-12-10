using Tyuiu.PrilukovDA.Sprint7.Project.V6.Lib;

namespace Tyuiu.PrilukovDA.Sprint7.Project.V6
{
    public partial class MainForm_PDA : Form
    {
        private DataService dataService_PDA = new DataService();
        private string[,] currentTable_PDA;
        private string currentFilePath_PDA;   // путь к открытому файлу

        // заголовки столбцов
        private readonly string[] columnHeaders_PDA =
        {
            "ID пациента",
            "Фамилия",
            "Имя",
            "Отчество",
            "Дата рождения",
            "ФИО врача",
            "Должность",
            "Специализация",
            "Диагноз",
            "Амбулаторное",
            "Нетрудоспособность (дни)",
            "Диспансерный учёт",
            "Примечание"
        };

        public MainForm_PDA()
        {
            InitializeComponent();
            InitEmptyTable_PDA();
        }

        private void InitEmptyTable_PDA()
        {
            currentTable_PDA = new string[0, columnHeaders_PDA.Length];
            SetupGridColumns_PDA();
        }

        // Создаём правильные столбцы, разрешаем ввод
        private void SetupGridColumns_PDA()
        {
            // очищаем старые столбцы
            dataGridViewTable_PDA.Columns.Clear();

            foreach (var header in columnHeaders_PDA)
            {
                dataGridViewTable_PDA.Columns.Add(header, header);
            }

            // Настройки для работы вручную
            dataGridViewTable_PDA.AllowUserToAddRows = true;    // можно добавлять новые строки
            dataGridViewTable_PDA.ReadOnly = false;             // можно редактировать ячейки
            dataGridViewTable_PDA.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
        }

        // загрузка csv
        private void buttonLoadData_PDA_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    currentFilePath_PDA = dlg.FileName;
                    currentTable_PDA = dataService_PDA.LoadCsv(currentFilePath_PDA);

                    if (currentTable_PDA.GetLength(1) == columnHeaders_PDA.Length)
                        DisplayTable_PDA(currentTable_PDA);
                    else
                    {
                        MessageBox.Show("Структура файла не соответствует ожидаемой.\nБудет создана пустая таблица.",
                            "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        InitEmptyTable_PDA();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки файла:\n" + ex.Message);
                }
            }
        }

        // сохранение csv
        private void buttonSaveData_PDA_Click(object sender, EventArgs e)
        {
            if (currentTable_PDA == null)
            {
                MessageBox.Show("Нет данных для сохранения.");
                return;
            }

            try
            {
                // собираем данные из DataGridView обратно в массив
                SaveGridToTableMatrix_PDA();

                if (string.IsNullOrEmpty(currentFilePath_PDA))
                {
                    MessageBox.Show("Файл не был загружен. Сначала откройте файл.");
                    return;
                }

                dataService_PDA.SaveCsv(currentFilePath_PDA, currentTable_PDA);
                MessageBox.Show("Файл успешно сохранён!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения:\n" + ex.Message);
            }
        }

        // сбор данных из таблицы
        private void SaveGridToTableMatrix_PDA()
        {
            int rows = dataGridViewTable_PDA.Rows.Count - 1; // последняя строка пустая
            int cols = columnHeaders_PDA.Length;

            currentTable_PDA = new string[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    currentTable_PDA[r, c] = dataGridViewTable_PDA.Rows[r].Cells[c].Value?.ToString() ?? "";
                }
            }
        }

        // отображение таблицы
        private void DisplayTable_PDA(string[,] table)
        {
            SetupGridColumns_PDA();
            dataGridViewTable_PDA.Rows.Clear();

            int rows = table.GetLength(0);
            int cols = table.GetLength(1);

            for (int r = 0; r < rows; r++)
            {
                string[] rowData = new string[cols];
                for (int c = 0; c < cols; c++)
                    rowData[c] = table[r, c];

                dataGridViewTable_PDA.Rows.Add(rowData);
            }
        }

        // поиск
        private void buttonSearch_PDA_Click(object sender, EventArgs e)
        {
            if (currentTable_PDA == null)
            {
                MessageBox.Show("Сначала загрузите файл или введите данные!");
                return;
            }

            SaveGridToTableMatrix_PDA();

            string query = textBoxSearch_PDA.Text.Trim();
            if (query == "") return;

            int column = comboBoxSearchColumn_PDA.SelectedIndex;
            if (column < 0)
            {
                MessageBox.Show("Выберите колонку для поиска.");
                return;
            }

            var result = dataService_PDA.Search(currentTable_PDA, column, query);
            DisplayTable_PDA(result);
        }

        // сортировка
        private void buttonSort_PDA_Click(object sender, EventArgs e)
        {
            if (currentTable_PDA == null)
            {
                MessageBox.Show("Нет данных для сортировки.");
                return;
            }

            SaveGridToTableMatrix_PDA();

            int column = comboBoxSortColumn_PDA.SelectedIndex;
            if (column < 0)
            {
                MessageBox.Show("Выберите колонку сортировки.");
                return;
            }

            currentTable_PDA = dataService_PDA.SortByColumn(currentTable_PDA, column);
            DisplayTable_PDA(currentTable_PDA);
        }

        // статистика
        private void buttonStatistics_PDA_Click(object sender, EventArgs e)
        {
            if (currentTable_PDA == null)
            {
                MessageBox.Show("Загрузите файл или введите данные!");
                return;
            }

            SaveGridToTableMatrix_PDA();

            int count = dataService_PDA.CountRows(currentTable_PDA);

            // Показываем простую статистику
            MessageBox.Show(
                $"Количество записей: {count}",
                "Статистика",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Строим гистограмму по диагнозам
            BuildDiagnosisChart_PDA();
        }

        // гистограмма по диагнозам
        private void BuildDiagnosisChart_PDA()
        {
            if (chartStatistics_PDA == null)
            {
                MessageBox.Show(
                    "Элемент графика (Chart) не создан на форме. Невозможно построить статистику.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            // Если таблица отсутствует
            if (currentTable_PDA == null)
            {
                MessageBox.Show("Нет данных для построения статистики.",
                    "Статистика", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rows = currentTable_PDA.GetLength(0);

            // Если таблица пуста (0 строк)
            if (rows == 0)
            {
                MessageBox.Show("Таблица пуста. Нечего анализировать.",
                    "Статистика", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int diagnosisColumnIndex = 8;
            var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            for (int r = 0; r < rows; r++)
            {
                string diagnosis = currentTable_PDA[r, diagnosisColumnIndex];

                if (string.IsNullOrWhiteSpace(diagnosis))
                    continue;

                if (!dict.ContainsKey(diagnosis))
                    dict[diagnosis] = 0;

                dict[diagnosis]++;
            }

            // Если диагнозов нет — тоже предупреждаем
            if (dict.Count == 0)
            {
                MessageBox.Show("В таблице отсутствуют данные по диагнозам.",
                    "Статистика", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Создаём серию, если её нет
            if (chartStatistics_PDA.Series.IndexOf("Series1") == -1)
            {
                chartStatistics_PDA.Series.Add("Series1");
                chartStatistics_PDA.Series["Series1"].ChartType =
                    System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            }

            var series = chartStatistics_PDA.Series["Series1"];
            series.Points.Clear();
            series.IsValueShownAsLabel = true;

            foreach (var pair in dict)
            {
                series.Points.AddXY(pair.Key, pair.Value);
            }

            chartStatistics_PDA.ChartAreas[0].RecalculateAxesScale();
        }


        private void menuAbout_PDA_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Система обработки данных «Поликлиника»\n" +
                "Автор: Прилуков Д.А.\n" +
                "Sprint 7, Project V6",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void menuHelp_PDA_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "1. Откройте CSV файл\n" +
                "2. Редактируйте данные прямо в таблице\n" +
                "3. Поиск, сортировка и статистика доступны сверху\n" +
                "4. Сохранение происходит в тот же файл",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Question
            );
        }

        private void menuOpenFile_PDA_Click(object sender, EventArgs e)
        {
            buttonLoadData_PDA_Click(sender, e);
        }

        private void menuSaveFile_PDA_Click(object sender, EventArgs e)
        {
            buttonSaveData_PDA_Click(sender, e);
        }
    }
}
