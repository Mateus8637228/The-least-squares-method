using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using The_least_squares_method.Models;
using The_least_squares_method.Services;
using DataPoint = The_least_squares_method.Models.DataPoint;

namespace The_least_squares_method
{
    public partial class Form1 : Form
    {
        private readonly LeastSquaresSolver _solver = new LeastSquaresSolver();
        private readonly DataGeneratorService _generator = new DataGeneratorService();
        private readonly DataImportService _importer = new DataImportService();

        private Font _fontRegular;
        private Font _fontBold;
        private Font _fontHeader;

        public Form1()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            _fontRegular = new Font("Consolas", 10.5F, FontStyle.Regular);
            _fontBold = new Font("Consolas", 10.5F, FontStyle.Bold);
            _fontHeader = new Font("Segoe UI", 11F, FontStyle.Bold);
            rtbResults.Font = _fontRegular;

            LoadDemoData();
            CalculateApproximation(false);
        }

        private void LoadDemoData()
        {
            var demo = new List<DataPoint>
            {
                new DataPoint(-3.0, 8.7),
                new DataPoint(-2.0, 3.8),
                new DataPoint(-1.0, 1.4),
                new DataPoint(0.0, 1.1),
                new DataPoint(1.0, 2.7),
                new DataPoint(2.0, 6.2),
                new DataPoint(3.0, 11.3)
            };

            SetPoints(demo);
        }

        private void SetPoints(IEnumerable<DataPoint> points)
        {
            dgvPoints.Rows.Clear();

            foreach (DataPoint point in points)
            {
                dgvPoints.Rows.Add(
                    point.X.ToString("0.######", CultureInfo.InvariantCulture),
                    point.Y.ToString("0.######", CultureInfo.InvariantCulture));
            }
        }

        private void menuCalcRun_Click(object sender, EventArgs e)
        {
            CalculateApproximation(true);
        }

        private void menuDataManual_Click(object sender, EventArgs e)
        {
            List<DataPoint> currentPoints = new List<DataPoint>();
            string readError;

            TryReadPoints(out currentPoints, out readError);

            using (var dialog = new ManualInputForm(currentPoints))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                SetPoints(dialog.Points);
                CalculateApproximation(true);
            }
        }

        private void menuDataGenerate_Click(object sender, EventArgs e)
        {
            using (var dialog = new DataGeneratorForm())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    List<DataPoint> points = _generator.Generate(dialog.Options);
                    SetPoints(points);
                    CalculateApproximation(true);
                }
                catch (Exception exception)
                {
                    ShowError("Не удалось сгенерировать данные", exception.Message);
                }
            }
        }

        private void menuDataClear_Click(object sender, EventArgs e)
        {
            dgvPoints.Rows.Clear();
            rtbResults.Clear();
            ClearChart();
        }

        private void menuFileLoadExcel_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Загрузка исходных точек";
                dialog.Filter =
                    "Excel и CSV (*.xlsx;*.xlsm;*.xls;*.csv;*.txt)|*.xlsx;*.xlsm;*.xls;*.csv;*.txt|" +
                    "Книга Excel (*.xlsx;*.xlsm)|*.xlsx;*.xlsm|" +
                    "Книга Excel 97-2003 (*.xls)|*.xls|" +
                    "CSV-файл (*.csv)|*.csv|" +
                    "Все файлы (*.*)|*.*";
                dialog.CheckFileExists = true;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    UseWaitCursor = true;

                    List<DataPoint> points = _importer.ImportFromFile(dialog.FileName);
                    SetPoints(points);
                    CalculateApproximation(true);

                    MessageBox.Show(
                        this,
                        "Успешно загружено точек: " + points.Count + ".",
                        "Загрузка завершена",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception exception)
                {
                    ShowError("Ошибка загрузки файла", exception.Message);
                }
                finally
                {
                    UseWaitCursor = false;
                }
            }
        }

        private async void menuFileLoadGoogle_Click(object sender, EventArgs e)
        {
            using (var dialog = new GoogleSheetsImportForm())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    UseWaitCursor = true;
                    menuStripMain.Enabled = false;

                    List<DataPoint> points = await _importer.ImportFromGoogleSheetsAsync(dialog.Url);
                    SetPoints(points);
                    CalculateApproximation(true);

                    MessageBox.Show(
                        this,
                        "Успешно загружено точек из Google Таблиц: " + points.Count + ".",
                        "Загрузка завершена",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception exception)
                {
                    ShowError("Ошибка загрузки из Google Таблиц", exception.Message);
                }
                finally
                {
                    UseWaitCursor = false;
                    menuStripMain.Enabled = true;
                }
            }
        }

        private void menuFileSaveReport_Click(object sender, EventArgs e)
        {
            if (rtbResults.TextLength == 0)
            {
                MessageBox.Show(
                    this,
                    "Сначала выполните расчёт (F5), чтобы было что сохранять.",
                    "Отчёт",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Сохранение отчёта";
                dialog.Filter = "Текстовый файл (*.txt)|*.txt";
                dialog.FileName = "Отчет_МНК.txt";
                dialog.OverwritePrompt = true;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    File.WriteAllText(dialog.FileName, BuildReport(), new UTF8Encoding(true));

                    MessageBox.Show(
                        this,
                        "Отчёт сохранён:\r\n" + dialog.FileName,
                        "Отчёт",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception exception)
                {
                    ShowError("Не удалось сохранить отчёт", exception.Message);
                }
            }
        }

        private string BuildReport()
        {
            var builder = new StringBuilder();
            builder.AppendLine("Лабораторная работа №3. Метод наименьших квадратов");
            builder.AppendLine("Дата: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm", CultureInfo.CurrentCulture));
            builder.AppendLine();

            List<DataPoint> points;
            string error;

            if (TryReadPoints(out points, out error))
            {
                builder.AppendLine("Исходные точки (N = " + points.Count + "):");
                builder.AppendLine("        X                 Y");

                foreach (DataPoint point in points)
                {
                    builder.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "{0,14:0.######}    {1,14:0.######}",
                        point.X,
                        point.Y);
                    builder.AppendLine();
                }
            }

            builder.AppendLine();
            builder.AppendLine("Результаты расчёта:");
            builder.AppendLine(rtbResults.Text);

            return builder.ToString();
        }

        private void menuFileExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvPoints_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            var textBox = e.Control as TextBox;

            if (textBox == null)
            {
                return;
            }

            textBox.KeyPress -= dgvPointsEditingControl_KeyPress;
            textBox.KeyPress += dgvPointsEditingControl_KeyPress;
        }

        private void dgvPointsEditingControl_KeyPress(object sender, KeyPressEventArgs e)
        {
            var textBox = sender as TextBox;

            if (textBox == null)
            {
                return;
            }

            char symbol = e.KeyChar;

            // Управляющие клавиши (Backspace, Delete, стрелки, Enter и т.п.) пропускаем.
            if (char.IsControl(symbol))
            {
                return;
            }

            if (char.IsDigit(symbol))
            {
                return;
            }

            string remaining = textBox.Text.Remove(textBox.SelectionStart, textBox.SelectionLength);

            if (symbol == '-')
            {
                if (textBox.SelectionStart != 0 || remaining.IndexOf('-') >= 0)
                {
                    e.Handled = true;
                }

                return;
            }

            if (symbol == '.' || symbol == ',')
            {
                if (remaining.IndexOf('.') >= 0 ||
                    remaining.IndexOf(',') >= 0 ||
                    !remaining.Any(char.IsDigit))
                {
                    e.Handled = true;
                }

                return;
            }

            // Буквы, пробелы и любые другие символы запрещены.
            e.Handled = true;
        }

        private void dgvPoints_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvPoints.Rows.Count)
            {
                return;
            }

            DataGridViewRow row = dgvPoints.Rows[e.RowIndex];

            if (row.IsNewRow)
            {
                return;
            }

            DataGridViewCell cell = row.Cells[e.ColumnIndex];
            string text = Convert.ToString(e.FormattedValue, CultureInfo.CurrentCulture) ?? string.Empty;

            if (text.Length == 0)
            {
                bool rowHasData = row.Cells
                    .Cast<DataGridViewCell>()
                    .Any(other => other.ColumnIndex != e.ColumnIndex &&
                                  !string.IsNullOrWhiteSpace(Convert.ToString(other.Value, CultureInfo.CurrentCulture)));

                if (rowHasData)
                {
                    e.Cancel = true;
                    MarkCellInvalid(cell);

                    MessageBox.Show(
                        this,
                        "В заполненной строке нельзя оставлять пустое значение.\r\n" +
                        "Введите число в ячейку " + (e.ColumnIndex == colX.Index ? "X" : "Y") + ".",
                        "Некорректный ввод",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                return;
            }

            if (text.Trim().Length == 0)
            {
                e.Cancel = true;
                MarkCellInvalid(cell);

                MessageBox.Show(
                    this,
                    "Пробелы недопустимы. Введите число без пробелов, например 3.5 или 3,5.",
                    "Некорректный ввод",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            double value;

            if (!NumberParser.TryParseStrict(text, out value))
            {
                e.Cancel = true;
                MarkCellInvalid(cell);

                MessageBox.Show(
                    this,
                    "Значение «" + text + "» недопустимо.\r\n" +
                    "Можно вводить только число из цифр, знака минус и одного разделителя: " +
                    "точки или запятой. Примеры: -12.5, 3,75, 0.\r\n" +
                    "Буквы, пробелы, плюс, экспонента и несколько разделителей запрещены.",
                    "Некорректный ввод",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            cell.ErrorText = string.Empty;
            cell.Style.BackColor = Color.Empty;
        }

        private void dgvPoints_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            e.Cancel = true;

            if (e.RowIndex >= 0 && e.RowIndex < dgvPoints.Rows.Count)
            {
                MarkCellInvalid(dgvPoints.Rows[e.RowIndex].Cells[e.ColumnIndex]);
            }

            MessageBox.Show(
                this,
                "Не удалось преобразовать введённое значение в число. " +
                "Используйте точку или запятую в качестве десятичного разделителя.",
                "Некорректный ввод",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private static void MarkCellInvalid(DataGridViewCell cell)
        {
            cell.ErrorText = "Введите корректное число.";
            cell.Style.BackColor = Color.MistyRose;
        }

        private bool TryReadPoints(out List<DataPoint> points, out string error)
        {
            points = new List<DataPoint>();
            error = null;

            foreach (DataGridViewRow row in dgvPoints.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                string xText = Convert.ToString(row.Cells[colX.Index].Value, CultureInfo.CurrentCulture) ?? string.Empty;
                string yText = Convert.ToString(row.Cells[colY.Index].Value, CultureInfo.CurrentCulture) ?? string.Empty;

                bool xEmpty = string.IsNullOrWhiteSpace(xText);
                bool yEmpty = string.IsNullOrWhiteSpace(yText);

                if (xEmpty && yEmpty)
                {
                    continue;
                }

                if (xEmpty || yEmpty)
                {
                    error = string.Format(
                        "Строка {0}: заполнены не все значения. Нужны и X, и Y.",
                        row.Index + 1);
                    return false;
                }

                double x;
                double y;

                if (!NumberParser.TryParseStrict(xText, out x) || !NumberParser.TryParseStrict(yText, out y))
                {
                    error = string.Format(
                        "Строка {0}: значения X и Y должны быть числами без пробелов и букв.\r\n" +
                        "Допустимы только цифры, знак минус и один разделитель — точка или запятая. " +
                        "Примеры: -12.5, 3,75, 0.",
                        row.Index + 1);
                    return false;
                }

                points.Add(new DataPoint(x, y));
            }

            if (points.Count == 0)
            {
                error = "В таблице нет ни одной точки. Добавьте данные или выполните генерацию.";
                return false;
            }

            return true;
        }

        private void CalculateApproximation(bool showDialogs)
        {
            List<DataPoint> points;
            string error;

            if (!TryReadPoints(out points, out error))
            {
                if (showDialogs)
                {
                    ShowError("Невозможно выполнить расчёт", error);
                }

                return;
            }

            if (points.Count < 2)
            {
                const string message = "Для линейной аппроксимации требуется не менее 2 точек.";

                ClearChart();
                PlotPoints(points);
                chartApproximation.ChartAreas[0].RecalculateAxesScale();
                rtbResults.Clear();
                AppendError("РАСЧЁТ НЕВЫПОЛНЕН", message);

                if (showDialogs)
                {
                    ShowError("Недостаточно данных", message);
                }

                return;
            }

            ClearChart();
            rtbResults.Clear();
            var failures = new List<string>();

            try
            {
                ApproximationResult linear = _solver.FitLinear(points);
                AppendResult(linear);
                PlotModel(linear, points, seriesLinear);
            }
            catch (Exception exception)
            {
                failures.Add("n = 1: " + exception.Message);
                AppendError("ЛИНЕЙНАЯ АППРОКСИМАЦИЯ (n = 1)", exception.Message);
            }

            if (points.Count >= 3)
            {
                try
                {
                    ApproximationResult quadratic = _solver.FitQuadratic(points);
                    AppendResult(quadratic);
                    PlotModel(quadratic, points, seriesQuadratic);
                }
                catch (Exception exception)
                {
                    failures.Add("n = 2: " + exception.Message);
                    AppendError("КВАДРАТИЧНАЯ АППРОКСИМАЦИЯ (n = 2)", exception.Message);
                }
            }
            else
            {
                AppendNote(
                    "Квадратичная аппроксимация (n = 2) недоступна: требуется не менее 3 точек " +
                    "с различными значениями X.");
            }

            PlotPoints(points);

            ChartArea area = chartApproximation.ChartAreas[0];
            area.RecalculateAxesScale();
            chartApproximation.Invalidate();

            if (showDialogs && failures.Count > 0)
            {
                ShowError(
                    "Не все модели удалось построить",
                    string.Join(Environment.NewLine + Environment.NewLine, failures));
            }
        }

        private void PlotPoints(IEnumerable<DataPoint> points)
        {
            seriesPoints.Points.Clear();

            foreach (DataPoint point in points)
            {
                seriesPoints.Points.AddXY(point.X, point.Y);
            }
        }

        private void PlotModel(
            ApproximationResult result,
            IReadOnlyList<DataPoint> points,
            Series series)
        {
            series.Points.Clear();

            double xMin = points.Min(point => point.X);
            double xMax = points.Max(point => point.X);
            double span = xMax - xMin;
            double padding = span > 0 ? span * 0.08 : Math.Max(1.0, Math.Abs(xMin) * 0.1);

            const int steps = 199;
            double left = xMin - padding;
            double right = xMax + padding;

            for (int i = 0; i <= steps; i++)
            {
                double x = left + (right - left) * i / steps;
                double y = _solver.EvaluatePolynomial(result.Coefficients, x);
                series.Points.AddXY(x, y);
            }
        }

        private void AppendResult(ApproximationResult result)
        {
            string title = result.Degree == 1
                ? "ЛИНЕЙНАЯ АППРОКСИМАЦИЯ (n = 1)"
                : "КВАДРАТИЧНАЯ АППРОКСИМАЦИЯ (n = 2)";

            AppendText(
                (rtbResults.TextLength == 0 ? string.Empty : Environment.NewLine) +
                "═══ " + title + " ═══" + Environment.NewLine,
                _fontHeader,
                Color.FromArgb(23, 78, 166));

            AppendText("Коэффициенты:" + Environment.NewLine, _fontBold, Color.Black);

            for (int i = 0; i < result.Coefficients.Length; i++)
            {
                AppendText(
                    string.Format(
                        CultureInfo.InvariantCulture,
                        "   a{0} = {1}{2}",
                        i,
                        LeastSquaresSolver.FormatNumber(result.Coefficients[i]),
                        Environment.NewLine),
                    _fontRegular,
                    Color.Black);
            }

            AppendText("Уравнение:" + Environment.NewLine, _fontBold, Color.Black);
            AppendText("   " + result.FormulaString + Environment.NewLine, _fontBold, Color.FromArgb(0, 110, 50));

            AppendText(
                string.Format(
                    CultureInfo.InvariantCulture,
                    "Сумма квадратов отклонений  S = {0}{1}",
                    result.Rss.ToString("0.######", CultureInfo.InvariantCulture),
                    Environment.NewLine),
                _fontRegular,
                Color.Black);

            AppendText(
                string.Format(
                    CultureInfo.InvariantCulture,
                    "Коэффициент детерминации    R² = {0}{1}",
                    result.RSquared.ToString("0.######", CultureInfo.InvariantCulture),
                    Environment.NewLine),
                _fontRegular,
                Color.Black);

            AppendText(
                string.Format(
                    CultureInfo.InvariantCulture,
                    "Количество точек            N = {0}{1}",
                    result.PointCount,
                    Environment.NewLine),
                _fontRegular,
                Color.Black);
        }

        private void AppendError(string title, string message)
        {
            AppendText(
                (rtbResults.TextLength == 0 ? string.Empty : Environment.NewLine) +
                "═══ " + title + " ═══" + Environment.NewLine,
                _fontHeader,
                Color.Firebrick);

            AppendText("Ошибка: " + message + Environment.NewLine, _fontRegular, Color.Firebrick);
        }

        private void AppendNote(string message)
        {
            AppendText(
                (rtbResults.TextLength == 0 ? string.Empty : Environment.NewLine) +
                "Примечание: " + message + Environment.NewLine,
                _fontRegular,
                Color.FromArgb(160, 100, 0));
        }

        private void AppendText(string text, Font font, Color color)
        {
            int start = rtbResults.TextLength;
            rtbResults.SelectionStart = start;
            rtbResults.SelectionLength = 0;
            rtbResults.SelectionFont = font;
            rtbResults.SelectionColor = color;
            rtbResults.AppendText(text);
            rtbResults.SelectionStart = rtbResults.TextLength;
            rtbResults.SelectionLength = 0;
        }

        private void ClearChart()
        {
            seriesPoints.Points.Clear();
            seriesLinear.Points.Clear();
            seriesQuadratic.Points.Clear();
            chartApproximation.ChartAreas[0].RecalculateAxesScale();
            chartApproximation.Invalidate();
        }

        private void ShowError(string caption, string message)
        {
            MessageBox.Show(
                this,
                message,
                caption,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
