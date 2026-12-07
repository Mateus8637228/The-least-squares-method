namespace The_least_squares_method
{
    partial class DataGeneratorForm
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
            this.lblCount = new System.Windows.Forms.Label();
            this.numCount = new System.Windows.Forms.NumericUpDown();
            this.lblXMin = new System.Windows.Forms.Label();
            this.numXMin = new System.Windows.Forms.NumericUpDown();
            this.lblXMax = new System.Windows.Forms.Label();
            this.numXMax = new System.Windows.Forms.NumericUpDown();
            this.lblTrend = new System.Windows.Forms.Label();
            this.cmbTrend = new System.Windows.Forms.ComboBox();
            this.lblNoise = new System.Windows.Forms.Label();
            this.numNoise = new System.Windows.Forms.NumericUpDown();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numXMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numXMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNoise)).BeginInit();
            this.SuspendLayout();
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(18, 25);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(110, 20);
            this.lblCount.TabIndex = 0;
            this.lblCount.Text = "Количество точек:";
            //
            // numCount
            //
            this.numCount.Location = new System.Drawing.Point(205, 22);
            this.numCount.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numCount.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            this.numCount.Name = "numCount";
            this.numCount.Size = new System.Drawing.Size(170, 27);
            this.numCount.TabIndex = 1;
            this.numCount.Value = new decimal(new int[] { 12, 0, 0, 0 });
            //
            // lblXMin
            //
            this.lblXMin.AutoSize = true;
            this.lblXMin.Location = new System.Drawing.Point(18, 65);
            this.lblXMin.Name = "lblXMin";
            this.lblXMin.Size = new System.Drawing.Size(89, 20);
            this.lblXMin.TabIndex = 2;
            this.lblXMin.Text = "Xmin:";
            //
            // numXMin
            //
            this.numXMin.DecimalPlaces = 2;
            this.numXMin.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numXMin.Location = new System.Drawing.Point(205, 62);
            this.numXMin.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numXMin.Minimum = new decimal(new int[] { 1000000, 0, 0, -2147483648 });
            this.numXMin.Name = "numXMin";
            this.numXMin.Size = new System.Drawing.Size(170, 27);
            this.numXMin.TabIndex = 3;
            this.numXMin.Value = new decimal(new int[] { 5, 0, 0, -2147483648 });
            //
            // lblXMax
            //
            this.lblXMax.AutoSize = true;
            this.lblXMax.Location = new System.Drawing.Point(18, 105);
            this.lblXMax.Name = "lblXMax";
            this.lblXMax.Size = new System.Drawing.Size(92, 20);
            this.lblXMax.TabIndex = 4;
            this.lblXMax.Text = "Xmax:";
            //
            // numXMax
            //
            this.numXMax.DecimalPlaces = 2;
            this.numXMax.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numXMax.Location = new System.Drawing.Point(205, 102);
            this.numXMax.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numXMax.Minimum = new decimal(new int[] { 1000000, 0, 0, -2147483648 });
            this.numXMax.Name = "numXMax";
            this.numXMax.Size = new System.Drawing.Size(170, 27);
            this.numXMax.TabIndex = 5;
            this.numXMax.Value = new decimal(new int[] { 5, 0, 0, 0 });
            //
            // lblTrend
            //
            this.lblTrend.AutoSize = true;
            this.lblTrend.Location = new System.Drawing.Point(18, 145);
            this.lblTrend.Name = "lblTrend";
            this.lblTrend.Size = new System.Drawing.Size(87, 20);
            this.lblTrend.TabIndex = 6;
            this.lblTrend.Text = "Тип тренда:";
            //
            // cmbTrend
            //
            this.cmbTrend.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTrend.FormattingEnabled = true;
            this.cmbTrend.Items.AddRange(new object[] {
            "Линейный",
            "Квадратичный"});
            this.cmbTrend.Location = new System.Drawing.Point(205, 142);
            this.cmbTrend.Name = "cmbTrend";
            this.cmbTrend.Size = new System.Drawing.Size(170, 28);
            this.cmbTrend.TabIndex = 7;
            //
            // lblNoise
            //
            this.lblNoise.AutoSize = true;
            this.lblNoise.Location = new System.Drawing.Point(18, 185);
            this.lblNoise.Name = "lblNoise";
            this.lblNoise.Size = new System.Drawing.Size(76, 20);
            this.lblNoise.TabIndex = 8;
            this.lblNoise.Text = "Уровень шума:";
            //
            // numNoise
            //
            this.numNoise.DecimalPlaces = 2;
            this.numNoise.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            this.numNoise.Location = new System.Drawing.Point(205, 182);
            this.numNoise.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numNoise.Name = "numNoise";
            this.numNoise.Size = new System.Drawing.Size(170, 27);
            this.numNoise.TabIndex = 9;
            this.numNoise.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblHint
            //
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Location = new System.Drawing.Point(18, 219);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(357, 42);
            this.lblHint.TabIndex = 10;
            this.lblHint.Text = "Шум — максимальное отклонение по Y. Значение 0 создаёт точки точно на тренде.";
            //
            // btnOk
            //
            this.btnOk.Location = new System.Drawing.Point(205, 269);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(80, 32);
            this.btnOk.TabIndex = 11;
            this.btnOk.Text = "ОК";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(295, 269);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 32);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            //
            // DataGeneratorForm
            //
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(393, 319);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.numNoise);
            this.Controls.Add(this.lblNoise);
            this.Controls.Add(this.cmbTrend);
            this.Controls.Add(this.lblTrend);
            this.Controls.Add(this.numXMax);
            this.Controls.Add(this.lblXMax);
            this.Controls.Add(this.numXMin);
            this.Controls.Add(this.lblXMin);
            this.Controls.Add(this.numCount);
            this.Controls.Add(this.lblCount);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DataGeneratorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Генерация данных";
            ((System.ComponentModel.ISupportInitialize)(this.numCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numXMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numXMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNoise)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.NumericUpDown numCount;
        private System.Windows.Forms.Label lblXMin;
        private System.Windows.Forms.NumericUpDown numXMin;
        private System.Windows.Forms.Label lblXMax;
        private System.Windows.Forms.NumericUpDown numXMax;
        private System.Windows.Forms.Label lblTrend;
        private System.Windows.Forms.ComboBox cmbTrend;
        private System.Windows.Forms.Label lblNoise;
        private System.Windows.Forms.NumericUpDown numNoise;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
    }
}
