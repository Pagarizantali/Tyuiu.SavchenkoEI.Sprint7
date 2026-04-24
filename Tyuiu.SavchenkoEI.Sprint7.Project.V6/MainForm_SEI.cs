using Tyuiu.SavchenkoEI.Sprint7.Project.V6.Lib;

namespace Tyuiu.SavchenkoEI.Sprint7.Project.V6
{
    public partial class MainForm_SEI : Form
    {
        private DataService dataService_SEI = new DataService();
        private string[,] currentTable_SEI;
        private string currentFilePath_SEI;   // путь к открытому файлу

        // заголовки столбцов
        private readonly string[] columnHeaders_SEI =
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

        public MainForm_SEI()
        {
            InitializeComponent();
            InitEmptyTable_SEI();
        }

        private void InitEmptyTable_SEI()
        {
            currentTable_SEI = new string[0, columnHeaders_SEI.Length];
            SetupGridColumns_SEI();
        }

        // Создаём правильные столбцы, разрешаем ввод
        private void SetupGridColumns_SEI()
        {
            // очищаем старые столбцы
            dataGridViewTable_SEI.Columns.Clear();

            foreach (var header in columnHeaders_SEI)
            {
                dataGridViewTable_SEI.Columns.Add(header, header);
            }

            // Настройки для работы вручную
            dataGridViewTable_SEI.AllowUserToAddRows = true;    // можно добавлять новые строки
            dataGridViewTable_SEI.ReadOnly = false;             // можно редактировать ячейки
            dataGridViewTable_SEI.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
        }

        // загрузка csv
        private void buttonLoadData_SEI_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    currentFilePath_SEI = dlg.FileName;
                    currentTable_SEI = dataService_SEI.LoadCsv(currentFilePath_SEI);

                    if (currentTable_SEI.GetLength(1) == columnHeaders_SEI.Length)
                        DisplayTable_SEI(currentTable_SEI);
                    else
                    {
                        MessageBox.Show("Структура файла не соответствует ожидаемой.\nБудет создана пустая таблица.",
                            "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        InitEmptyTable_SEI();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки файла:\n" + ex.Message);
                }
            }
        }

        // сохранение csv
        private void buttonSaveData_SEI_Click(object sender, EventArgs e)
        {
            if (currentTable_SEI == null)
            {
                MessageBox.Show("Нет данных для сохранения.");
                return;
            }

            try
            {
                // собираем данные из DataGridView обратно в массив
                SaveGridToTableMatrix_SEI();

                if (string.IsNullOrEmpty(currentFilePath_SEI))
                {
                    MessageBox.Show("Файл не был загружен. Сначала откройте файл.");
                    return;
                }

                dataService_SEI.SaveCsv(currentFilePath_SEI, currentTable_SEI);
                MessageBox.Show("Файл успешно сохранён!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения:\n" + ex.Message);
            }
        }

        // сбор данных из таблицы
        private void SaveGridToTableMatrix_SEI()
        {
            int rows = dataGridViewTable_SEI.Rows.Count - 1; // последняя строка пустая
            int cols = columnHeaders_SEI.Length;

            currentTable_SEI = new string[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    currentTable_SEI[r, c] = dataGridViewTable_SEI.Rows[r].Cells[c].Value?.ToString() ?? "";
                }
            }
        }

        // отображение таблицы
        private void DisplayTable_SEI(string[,] table)
        {
            SetupGridColumns_SEI();
            dataGridViewTable_SEI.Rows.Clear();

            int rows = table.GetLength(0);
            int cols = table.GetLength(1);

            for (int r = 0; r < rows; r++)
            {
                string[] rowData = new string[cols];
                for (int c = 0; c < cols; c++)
                    rowData[c] = table[r, c];

                dataGridViewTable_SEI.Rows.Add(rowData);
            }
        }

        // поиск
        private void buttonSearch_SEI_Click(object sender, EventArgs e)
        {
            if (currentTable_SEI == null)
            {
                MessageBox.Show("Сначала загрузите файл или введите данные!");
                return;
            }

            SaveGridToTableMatrix_SEI();

            string query = textBoxSearch_SEI.Text.Trim();
            if (query == "") return;

            int column = comboBoxSearchColumn_SEI.SelectedIndex;
            if (column < 0)
            {
                MessageBox.Show("Выберите колонку для поиска.");
                return;
            }

            var result = dataService_SEI.Search(currentTable_SEI, column, query);
            DisplayTable_SEI(result);
        }

        // сортировка
        private void buttonSort_SEI_Click(object sender, EventArgs e)
        {
            if (currentTable_SEI == null)
            {
                MessageBox.Show("Нет данных для сортировки.");
                return;
            }

            SaveGridToTableMatrix_SEI();

            int column = comboBoxSortColumn_SEI.SelectedIndex;
            if (column < 0)
            {
                MessageBox.Show("Выберите колонку сортировки.");
                return;
            }

            currentTable_SEI = dataService_SEI.SortByColumn(currentTable_SEI, column);
            DisplayTable_SEI(currentTable_SEI);
        }

        // статистика
        private void buttonStatistics_SEI_Click(object sender, EventArgs e)
        {
            if (currentTable_SEI == null)
            {
                MessageBox.Show("Загрузите файл или введите данные!");
                return;
            }

            SaveGridToTableMatrix_SEI();

            int count = dataService_SEI.CountRows(currentTable_SEI);

            // Показываем простую статистику
            MessageBox.Show(
                $"Количество записей: {count}",
                "Статистика",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Строим гистограмму по диагнозам
            BuildDiagnosisChart_SEI();
        }

        // гистограмма по диагнозам
        private void BuildDiagnosisChart_SEI()
        {
            if (chartStatistics_SEI == null)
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
            if (currentTable_SEI == null)
            {
                MessageBox.Show("Нет данных для построения статистики.",
                    "Статистика", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rows = currentTable_SEI.GetLength(0);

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
                string diagnosis = currentTable_SEI[r, diagnosisColumnIndex];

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
            if (chartStatistics_SEI.Series.IndexOf("Series1") == -1)
            {
                chartStatistics_SEI.Series.Add("Series1");
                chartStatistics_SEI.Series["Series1"].ChartType =
                    System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            }

            var series = chartStatistics_SEI.Series["Series1"];
            series.Points.Clear();
            series.IsValueShownAsLabel = true;

            foreach (var pair in dict)
            {
                series.Points.AddXY(pair.Key, pair.Value);
            }

            chartStatistics_SEI.ChartAreas[0].RecalculateAxesScale();
        }


        private void menuAbout_SEI_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Система обработки данных «Поликлиника»\n" +
                "Автор: Савченко Е.И.\n" +
                "Sprint 7, Project V6",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void menuHelp_SEI_Click(object sender, EventArgs e)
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

        private void menuOpenFile_SEI_Click(object sender, EventArgs e)
        {
            buttonLoadData_SEI_Click(sender, e);
        }

        private void menuSaveFile_SEI_Click(object sender, EventArgs e)
        {
            buttonSaveData_SEI_Click(sender, e);
        }
    }
}
