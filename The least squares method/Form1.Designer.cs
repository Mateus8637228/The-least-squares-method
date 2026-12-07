namespace The_least_squares_method
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartAreaMain = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legendMain = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Title chartTitle = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.menuStripMain = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileLoadExcel = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileLoadGoogle = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileSaveReport = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.menuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuData = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDataManual = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDataGenerate = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDataSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.menuDataClear = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCalc = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCalcRun = new System.Windows.Forms.ToolStripMenuItem();
            this.splitContainerMain = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanelLeft = new System.Windows.Forms.TableLayoutPanel();
            this.groupBoxInput = new System.Windows.Forms.GroupBox();
            this.dgvPoints = new System.Windows.Forms.DataGridView();
            this.colX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblInputHint = new System.Windows.Forms.Label();
            this.groupBoxResults = new System.Windows.Forms.GroupBox();
            this.rtbResults = new System.Windows.Forms.RichTextBox();
            this.chartApproximation = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.seriesPoints = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.seriesLinear = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.seriesQuadratic = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.menuStripMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            this.tableLayoutPanelLeft.SuspendLayout();
            this.groupBoxInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPoints)).BeginInit();
            this.groupBoxResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartApproximation)).BeginInit();
            this.SuspendLayout();
            //
            // menuStripMain
            //
            this.menuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile,
            this.menuData,
            this.menuCalc});
            this.menuStripMain.Location = new System.Drawing.Point(0, 0);
            this.menuStripMain.Name = "menuStripMain";
            this.menuStripMain.Size = new System.Drawing.Size(1224, 28);
            this.menuStripMain.TabIndex = 0;
            this.menuStripMain.Text = "menuStripMain";
            //
            // menuFile
            //
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFileLoadExcel,
            this.menuFileLoadGoogle,
            this.menuFileSaveReport,
            this.menuFileSeparator,
            this.menuFileExit});
            this.menuFile.Name = "menuFile";
            this.menuFile.Size = new System.Drawing.Size(59, 24);
            this.menuFile.Text = "Файл";
            //
            // menuFileLoadExcel
            //
            this.menuFileLoadExcel.Name = "menuFileLoadExcel";
            this.menuFileLoadExcel.Size = new System.Drawing.Size(320, 24);
            this.menuFileLoadExcel.Text = "Загрузить из Excel (.xlsx / .xls / .csv)...";
            this.menuFileLoadExcel.Click += new System.EventHandler(this.menuFileLoadExcel_Click);
            //
            // menuFileLoadGoogle
            //
            this.menuFileLoadGoogle.Name = "menuFileLoadGoogle";
            this.menuFileLoadGoogle.Size = new System.Drawing.Size(320, 24);
            this.menuFileLoadGoogle.Text = "Загрузить из Google Таблиц...";
            this.menuFileLoadGoogle.Click += new System.EventHandler(this.menuFileLoadGoogle_Click);
            //
            // menuFileSaveReport
            //
            this.menuFileSaveReport.Name = "menuFileSaveReport";
            this.menuFileSaveReport.Size = new System.Drawing.Size(320, 24);
            this.menuFileSaveReport.Text = "Сохранить результаты в отчёт (.txt)...";
            this.menuFileSaveReport.Click += new System.EventHandler(this.menuFileSaveReport_Click);
            //
            // menuFileSeparator
            //
            this.menuFileSeparator.Name = "menuFileSeparator";
            this.menuFileSeparator.Size = new System.Drawing.Size(317, 6);
            //
            // menuFileExit
            //
            this.menuFileExit.Name = "menuFileExit";
            this.menuFileExit.Size = new System.Drawing.Size(320, 24);
            this.menuFileExit.Text = "Выход";
            this.menuFileExit.Click += new System.EventHandler(this.menuFileExit_Click);
            //
            // menuData
            //
            this.menuData.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuDataManual,
            this.menuDataGenerate,
            this.menuDataSeparator,
            this.menuDataClear});
            this.menuData.Name = "menuData";
            this.menuData.Size = new System.Drawing.Size(72, 24);
            this.menuData.Text = "Данные";
            //
            // menuDataManual
            //
            this.menuDataManual.Name = "menuDataManual";
            this.menuDataManual.Size = new System.Drawing.Size(319, 24);
            this.menuDataManual.Text = "Ручной ввод...";
            this.menuDataManual.Click += new System.EventHandler(this.menuDataManual_Click);
            //
            // menuDataGenerate
            //
            this.menuDataGenerate.Name = "menuDataGenerate";
            this.menuDataGenerate.Size = new System.Drawing.Size(319, 24);
            this.menuDataGenerate.Text = "Сгенерировать данные...";
            this.menuDataGenerate.Click += new System.EventHandler(this.menuDataGenerate_Click);
            //
            // menuDataSeparator
            //
            this.menuDataSeparator.Name = "menuDataSeparator";
            this.menuDataSeparator.Size = new System.Drawing.Size(316, 6);
            //
            // menuDataClear
            //
            this.menuDataClear.Name = "menuDataClear";
            this.menuDataClear.Size = new System.Drawing.Size(319, 24);
            this.menuDataClear.Text = "Очистить таблицу и графики";
            this.menuDataClear.Click += new System.EventHandler(this.menuDataClear_Click);
            //
            // menuCalc
            //
            this.menuCalc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuCalcRun});
            this.menuCalc.Name = "menuCalc";
            this.menuCalc.Size = new System.Drawing.Size(73, 24);
            this.menuCalc.Text = "Расчёт";
            //
            // menuCalcRun
            //
            this.menuCalcRun.Name = "menuCalcRun";
            this.menuCalcRun.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.menuCalcRun.ShowShortcutKeys = true;
            this.menuCalcRun.Size = new System.Drawing.Size(299, 24);
            this.menuCalcRun.Text = "Рассчитать МНК (n = 1 и n = 2)";
            this.menuCalcRun.Click += new System.EventHandler(this.menuCalcRun_Click);
            //
            // splitContainerMain
            //
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainerMain.Location = new System.Drawing.Point(0, 28);
            this.splitContainerMain.Name = "splitContainerMain";
            //
            // splitContainerMain.Panel1
            //
            this.splitContainerMain.Panel1.Controls.Add(this.tableLayoutPanelLeft);
            this.splitContainerMain.Panel1MinSize = 380;
            //
            // splitContainerMain.Panel2
            //
            this.splitContainerMain.Panel2.Controls.Add(this.chartApproximation);
            this.splitContainerMain.Panel2MinSize = 340;
            this.splitContainerMain.Size = new System.Drawing.Size(1224, 732);
            this.splitContainerMain.SplitterDistance = 600;
            this.splitContainerMain.SplitterWidth = 6;
            this.splitContainerMain.TabIndex = 1;
            //
            // tableLayoutPanelLeft
            //
            this.tableLayoutPanelLeft.ColumnCount = 1;
            this.tableLayoutPanelLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelLeft.Controls.Add(this.groupBoxInput, 0, 0);
            this.tableLayoutPanelLeft.Controls.Add(this.groupBoxResults, 0, 1);
            this.tableLayoutPanelLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelLeft.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanelLeft.Name = "tableLayoutPanelLeft";
            this.tableLayoutPanelLeft.Padding = new System.Windows.Forms.Padding(6);
            this.tableLayoutPanelLeft.RowCount = 2;
            this.tableLayoutPanelLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.tableLayoutPanelLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.tableLayoutPanelLeft.Size = new System.Drawing.Size(600, 732);
            this.tableLayoutPanelLeft.TabIndex = 0;
            //
            // groupBoxInput
            //
            this.groupBoxInput.Controls.Add(this.dgvPoints);
            this.groupBoxInput.Controls.Add(this.lblInputHint);
            this.groupBoxInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxInput.Location = new System.Drawing.Point(9, 9);
            this.groupBoxInput.Name = "groupBoxInput";
            this.groupBoxInput.Size = new System.Drawing.Size(588, 397);
            this.groupBoxInput.TabIndex = 0;
            this.groupBoxInput.TabStop = false;
            this.groupBoxInput.Text = "Исходные точки";
            //
            // dgvPoints
            //
            this.dgvPoints.AllowUserToAddRows = true;
            this.dgvPoints.AllowUserToDeleteRows = true;
            this.dgvPoints.AllowUserToResizeRows = false;
            this.dgvPoints.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPoints.BackgroundColor = System.Drawing.Color.White;
            this.dgvPoints.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvPoints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPoints.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colX,
            this.colY});
            this.dgvPoints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPoints.Location = new System.Drawing.Point(3, 60);
            this.dgvPoints.MultiSelect = false;
            this.dgvPoints.Name = "dgvPoints";
            this.dgvPoints.RowHeadersVisible = false;
            this.dgvPoints.RowTemplate.Height = 26;
            this.dgvPoints.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvPoints.Size = new System.Drawing.Size(582, 334);
            this.dgvPoints.TabIndex = 1;
            this.dgvPoints.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgvPoints_CellValidating);
            this.dgvPoints.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvPoints_DataError);
            this.dgvPoints.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgvPoints_EditingControlShowing);
            //
            // colX
            //
            this.colX.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colX.HeaderText = "X";
            this.colX.Name = "colX";
            this.colX.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colY
            //
            this.colY.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colY.HeaderText = "Y";
            this.colY.Name = "colY";
            this.colY.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // lblInputHint
            //
            this.lblInputHint.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInputHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblInputHint.Location = new System.Drawing.Point(3, 23);
            this.lblInputHint.Name = "lblInputHint";
            this.lblInputHint.Size = new System.Drawing.Size(582, 37);
            this.lblInputHint.TabIndex = 0;
            this.lblInputHint.Text = "Введите координаты точек (X и Y). Допустимы только цифры, знак минус и один разделитель — точка или запятая. Буквы и пробелы внутри числа запрещены.";
            //
            // groupBoxResults
            //
            this.groupBoxResults.Controls.Add(this.rtbResults);
            this.groupBoxResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxResults.Location = new System.Drawing.Point(9, 412);
            this.groupBoxResults.Name = "groupBoxResults";
            this.groupBoxResults.Size = new System.Drawing.Size(588, 311);
            this.groupBoxResults.TabIndex = 1;
            this.groupBoxResults.TabStop = false;
            this.groupBoxResults.Text = "Результаты расчёта";
            //
            // rtbResults
            //
            this.rtbResults.BackColor = System.Drawing.Color.White;
            this.rtbResults.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbResults.DetectUrls = false;
            this.rtbResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbResults.Font = new System.Drawing.Font("Consolas", 10.5F);
            this.rtbResults.Location = new System.Drawing.Point(3, 23);
            this.rtbResults.Name = "rtbResults";
            this.rtbResults.ReadOnly = true;
            this.rtbResults.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbResults.Size = new System.Drawing.Size(582, 285);
            this.rtbResults.TabIndex = 0;
            this.rtbResults.Text = "";
            //
            // chartApproximation
            //
            this.chartApproximation.BackColor = System.Drawing.Color.White;
            chartAreaMain.AxisX.IsStartedFromZero = false;
            chartAreaMain.AxisX.LineColor = System.Drawing.Color.Gray;
            chartAreaMain.AxisX.MajorGrid.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            chartAreaMain.AxisX.Title = "X";
            chartAreaMain.AxisX.TitleFont = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            chartAreaMain.AxisY.IsStartedFromZero = false;
            chartAreaMain.AxisY.LineColor = System.Drawing.Color.Gray;
            chartAreaMain.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            chartAreaMain.AxisY.Title = "Y";
            chartAreaMain.AxisY.TitleFont = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            chartAreaMain.Name = "chartAreaMain";
            this.chartApproximation.ChartAreas.Add(chartAreaMain);
            this.chartApproximation.Dock = System.Windows.Forms.DockStyle.Fill;
            legendMain.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
            legendMain.Font = new System.Drawing.Font("Segoe UI", 9F);
            legendMain.Name = "legendMain";
            this.chartApproximation.Legends.Add(legendMain);
            this.chartApproximation.Location = new System.Drawing.Point(0, 0);
            this.chartApproximation.Name = "chartApproximation";
            this.seriesPoints.ChartArea = "chartAreaMain";
            this.seriesPoints.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Point;
            this.seriesPoints.Color = System.Drawing.Color.DodgerBlue;
            this.seriesPoints.Legend = "legendMain";
            this.seriesPoints.MarkerBorderColor = System.Drawing.Color.Navy;
            this.seriesPoints.MarkerBorderWidth = 1;
            this.seriesPoints.MarkerColor = System.Drawing.Color.DodgerBlue;
            this.seriesPoints.MarkerSize = 9;
            this.seriesPoints.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            this.seriesPoints.Name = "Исходные точки";
            this.seriesLinear.BorderWidth = 2;
            this.seriesLinear.ChartArea = "chartAreaMain";
            this.seriesLinear.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            this.seriesLinear.Color = System.Drawing.Color.Firebrick;
            this.seriesLinear.Legend = "legendMain";
            this.seriesLinear.Name = "Линейная (n = 1)";
            this.seriesQuadratic.BorderWidth = 2;
            this.seriesQuadratic.ChartArea = "chartAreaMain";
            this.seriesQuadratic.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            this.seriesQuadratic.Color = System.Drawing.Color.SeaGreen;
            this.seriesQuadratic.Legend = "legendMain";
            this.seriesQuadratic.Name = "Квадратичная (n = 2)";
            this.chartApproximation.Series.Add(this.seriesPoints);
            this.chartApproximation.Series.Add(this.seriesLinear);
            this.chartApproximation.Series.Add(this.seriesQuadratic);
            this.chartApproximation.Size = new System.Drawing.Size(618, 732);
            this.chartApproximation.TabIndex = 0;
            this.chartApproximation.Text = "chartApproximation";
            chartTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            chartTitle.Name = "chartTitle";
            chartTitle.Text = "Аппроксимация методом наименьших квадратов";
            this.chartApproximation.Titles.Add(chartTitle);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1224, 760);
            this.Controls.Add(this.splitContainerMain);
            this.Controls.Add(this.menuStripMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStripMain;
            this.MinimumSize = new System.Drawing.Size(1000, 620);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторная работа №3 — Метод наименьших квадратов";
            this.menuStripMain.ResumeLayout(false);
            this.menuStripMain.PerformLayout();
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            this.tableLayoutPanelLeft.ResumeLayout(false);
            this.groupBoxInput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPoints)).EndInit();
            this.groupBoxResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartApproximation)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripMain;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuFileLoadExcel;
        private System.Windows.Forms.ToolStripMenuItem menuFileLoadGoogle;
        private System.Windows.Forms.ToolStripMenuItem menuFileSaveReport;
        private System.Windows.Forms.ToolStripSeparator menuFileSeparator;
        private System.Windows.Forms.ToolStripMenuItem menuFileExit;
        private System.Windows.Forms.ToolStripMenuItem menuData;
        private System.Windows.Forms.ToolStripMenuItem menuDataManual;
        private System.Windows.Forms.ToolStripMenuItem menuDataGenerate;
        private System.Windows.Forms.ToolStripSeparator menuDataSeparator;
        private System.Windows.Forms.ToolStripMenuItem menuDataClear;
        private System.Windows.Forms.ToolStripMenuItem menuCalc;
        private System.Windows.Forms.ToolStripMenuItem menuCalcRun;
        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelLeft;
        private System.Windows.Forms.GroupBox groupBoxInput;
        private System.Windows.Forms.DataGridView dgvPoints;
        private System.Windows.Forms.DataGridViewTextBoxColumn colX;
        private System.Windows.Forms.DataGridViewTextBoxColumn colY;
        private System.Windows.Forms.Label lblInputHint;
        private System.Windows.Forms.GroupBox groupBoxResults;
        private System.Windows.Forms.RichTextBox rtbResults;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartApproximation;
        private System.Windows.Forms.DataVisualization.Charting.Series seriesPoints;
        private System.Windows.Forms.DataVisualization.Charting.Series seriesLinear;
        private System.Windows.Forms.DataVisualization.Charting.Series seriesQuadratic;
    }
}
