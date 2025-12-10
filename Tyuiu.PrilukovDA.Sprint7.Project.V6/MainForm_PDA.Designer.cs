namespace Tyuiu.PrilukovDA.Sprint7.Project.V6
{
    partial class MainForm_PDA
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip_PDA;

        private System.Windows.Forms.ToolStripMenuItem menuFile_PDA;
        private System.Windows.Forms.ToolStripMenuItem menuOpenFile_PDA;
        private System.Windows.Forms.ToolStripMenuItem menuSaveFile_PDA;

        private System.Windows.Forms.ToolStripMenuItem menuStatistics_PDA;
        private System.Windows.Forms.ToolStripMenuItem menuHelp_PDA;
        private System.Windows.Forms.ToolStripMenuItem menuAbout_PDA;

        private System.Windows.Forms.DataGridView dataGridViewTable_PDA;

        private System.Windows.Forms.Label labelSearch_PDA;
        private System.Windows.Forms.TextBox textBoxSearch_PDA;

        private System.Windows.Forms.ComboBox comboBoxSearchColumn_PDA;
        private System.Windows.Forms.ComboBox comboBoxSortColumn_PDA;

        private System.Windows.Forms.DataVisualization.Charting.Chart chartStatistics_PDA;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }


        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            menuStrip_PDA = new MenuStrip();

            menuFile_PDA = new ToolStripMenuItem();
            menuOpenFile_PDA = new ToolStripMenuItem();
            menuSaveFile_PDA = new ToolStripMenuItem();

            menuStatistics_PDA = new ToolStripMenuItem();
            menuHelp_PDA = new ToolStripMenuItem();
            menuAbout_PDA = new ToolStripMenuItem();

            dataGridViewTable_PDA = new DataGridView();
            labelSearch_PDA = new Label();
            textBoxSearch_PDA = new TextBox();
            comboBoxSortColumn_PDA = new ComboBox();

            chartStatistics_PDA = new System.Windows.Forms.DataVisualization.Charting.Chart();


            // ============ MENU STRIP ============

            // Файл
            menuFile_PDA.Text = "Файл";
            menuOpenFile_PDA.Text = "Открыть";
            menuSaveFile_PDA.Text = "Сохранить";

            menuOpenFile_PDA.Click += menuOpenFile_PDA_Click;
            menuSaveFile_PDA.Click += menuSaveFile_PDA_Click;

            menuFile_PDA.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuOpenFile_PDA,
                menuSaveFile_PDA
            });

            // Статистика
            menuStatistics_PDA.Text = "Статистика";
            menuStatistics_PDA.Click += buttonStatistics_PDA_Click;

            // Справка
            menuHelp_PDA.Text = "Справка";
            menuHelp_PDA.Click += menuHelp_PDA_Click;

            // О программе
            menuAbout_PDA.Text = "О программе";
            menuAbout_PDA.Click += menuAbout_PDA_Click;

            // Добавляем ВСЁ меню в одну строку
            menuStrip_PDA.Items.AddRange(new ToolStripItem[]
            {
                menuFile_PDA,
                menuStatistics_PDA,
                menuHelp_PDA,
                menuAbout_PDA
            });

            menuStrip_PDA.Location = new Point(0, 0);
            menuStrip_PDA.Size = new Size(940, 24);


            // ============ TABLE ============

            dataGridViewTable_PDA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewTable_PDA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewTable_PDA.Location = new Point(10, 120);
            dataGridViewTable_PDA.Size = new Size(900, 350);


            // ============ SEARCH ============

            labelSearch_PDA.Location = new Point(15, 70);
            labelSearch_PDA.Text = "Поиск:";
            labelSearch_PDA.Size = new Size(49, 20);

            textBoxSearch_PDA.Location = new Point(70, 67);
            textBoxSearch_PDA.Size = new Size(150, 23);


            // ============ SORT ============

            comboBoxSortColumn_PDA.Location = new Point(0, 0);
            comboBoxSortColumn_PDA.Size = new Size(121, 23);


            // ============ CHART ============

            var chartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            var series = new System.Windows.Forms.DataVisualization.Charting.Series();

            chartArea.Name = "ChartArea1";
            chartStatistics_PDA.ChartAreas.Add(chartArea);

            series.Name = "Series1";
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            chartStatistics_PDA.Series.Add(series);

            chartStatistics_PDA.Location = new Point(10, 480);
            chartStatistics_PDA.Size = new Size(900, 250);
            chartStatistics_PDA.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;


            // ============ FORM ============

            ClientSize = new Size(940, 750);

            Controls.Add(menuStrip_PDA);
            Controls.Add(dataGridViewTable_PDA);
            Controls.Add(labelSearch_PDA);
            Controls.Add(textBoxSearch_PDA);
            Controls.Add(comboBoxSortColumn_PDA);
            Controls.Add(chartStatistics_PDA);

            MainMenuStrip = menuStrip_PDA;
            Name = "MainForm_PDA";
            Text = "ИС Поликлиника — Прилуков Д.А.";
        }
    }
}
