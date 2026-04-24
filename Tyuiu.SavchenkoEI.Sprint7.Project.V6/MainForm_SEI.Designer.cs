namespace Tyuiu.SavchenkoEI.Sprint7.Project.V6
{
    partial class MainForm_SEI
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip_SEI;

        private System.Windows.Forms.ToolStripMenuItem menuFile_SEI;
        private System.Windows.Forms.ToolStripMenuItem menuOpenFile_SEI;
        private System.Windows.Forms.ToolStripMenuItem menuSaveFile_SEI;

        private System.Windows.Forms.ToolStripMenuItem menuStatistics_SEI;
        private System.Windows.Forms.ToolStripMenuItem menuHelp_SEI;
        private System.Windows.Forms.ToolStripMenuItem menuAbout_SEI;

        private System.Windows.Forms.DataGridView dataGridViewTable_SEI;

        private System.Windows.Forms.Label labelSearch_SEI;
        private System.Windows.Forms.TextBox textBoxSearch_SEI;

        private System.Windows.Forms.ComboBox comboBoxSearchColumn_SEI;
        private System.Windows.Forms.ComboBox comboBoxSortColumn_SEI;

        private System.Windows.Forms.DataVisualization.Charting.Chart chartStatistics_SEI;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }


        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            menuStrip_SEI = new MenuStrip();

            menuFile_SEI = new ToolStripMenuItem();
            menuOpenFile_SEI = new ToolStripMenuItem();
            menuSaveFile_SEI = new ToolStripMenuItem();

            menuStatistics_SEI = new ToolStripMenuItem();
            menuHelp_SEI = new ToolStripMenuItem();
            menuAbout_SEI = new ToolStripMenuItem();

            dataGridViewTable_SEI = new DataGridView();
            labelSearch_SEI = new Label();
            textBoxSearch_SEI = new TextBox();
            comboBoxSortColumn_SEI = new ComboBox();

            chartStatistics_SEI = new System.Windows.Forms.DataVisualization.Charting.Chart();


            // ============ MENU STRIP ============

            // Файл
            menuFile_SEI.Text = "Файл";
            menuOpenFile_SEI.Text = "Открыть";
            menuSaveFile_SEI.Text = "Сохранить";

            menuOpenFile_SEI.Click += menuOpenFile_SEI_Click;
            menuSaveFile_SEI.Click += menuSaveFile_SEI_Click;

            menuFile_SEI.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuOpenFile_SEI,
                menuSaveFile_SEI
            });

            // Статистика
            menuStatistics_SEI.Text = "Статистика";
            menuStatistics_SEI.Click += buttonStatistics_SEI_Click;

            // Справка
            menuHelp_SEI.Text = "Справка";
            menuHelp_SEI.Click += menuHelp_SEI_Click;

            // О программе
            menuAbout_SEI.Text = "О программе";
            menuAbout_SEI.Click += menuAbout_SEI_Click;

            // Добавляем ВСЁ меню в одну строку
            menuStrip_SEI.Items.AddRange(new ToolStripItem[]
            {
                menuFile_SEI,
                menuStatistics_SEI,
                menuHelp_SEI,
                menuAbout_SEI
            });

            menuStrip_SEI.Location = new Point(0, 0);
            menuStrip_SEI.Size = new Size(940, 24);


            // ============ TABLE ============

            dataGridViewTable_SEI.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewTable_SEI.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewTable_SEI.Location = new Point(10, 120);
            dataGridViewTable_SEI.Size = new Size(900, 350);


            // ============ SEARCH ============

            labelSearch_SEI.Location = new Point(15, 70);
            labelSearch_SEI.Text = "Поиск:";
            labelSearch_SEI.Size = new Size(49, 20);

            textBoxSearch_SEI.Location = new Point(70, 67);
            textBoxSearch_SEI.Size = new Size(150, 23);


            // ============ SORT ============

            comboBoxSortColumn_SEI.Location = new Point(0, 0);
            comboBoxSortColumn_SEI.Size = new Size(121, 23);


            // ============ CHART ============

            var chartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            var series = new System.Windows.Forms.DataVisualization.Charting.Series();

            chartArea.Name = "ChartArea1";
            chartStatistics_SEI.ChartAreas.Add(chartArea);

            series.Name = "Series1";
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            chartStatistics_SEI.Series.Add(series);

            chartStatistics_SEI.Location = new Point(10, 480);
            chartStatistics_SEI.Size = new Size(900, 250);
            chartStatistics_SEI.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;


            // ============ FORM ============

            ClientSize = new Size(940, 750);

            Controls.Add(menuStrip_SEI);
            Controls.Add(dataGridViewTable_SEI);
            Controls.Add(labelSearch_SEI);
            Controls.Add(textBoxSearch_SEI);
            Controls.Add(comboBoxSortColumn_SEI);
            Controls.Add(chartStatistics_SEI);

            MainMenuStrip = menuStrip_SEI;
            Name = "MainForm_SEI";
            Text = "ИС Поликлиника — Савченко Е.И.";
        }
    }
}
