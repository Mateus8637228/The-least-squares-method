using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using The_least_squares_method.Models;
using The_least_squares_method.Services;

namespace The_least_squares_method
{
    public partial class ManualInputForm : Form
    {
        private readonly List<DataPoint> _points = new List<DataPoint>();

        public ManualInputForm()
        {
            InitializeComponent();
        }

        public ManualInputForm(IEnumerable<DataPoint> initialPoints) : this()
        {
            if (initialPoints == null)
            {
                return;
            }

            var builder = new StringBuilder();

            foreach (DataPoint point in initialPoints)
            {
                builder.Append(point.X.ToString("0.######", CultureInfo.InvariantCulture));
                builder.Append("; ");
                builder.Append(point.Y.ToString("0.######", CultureInfo.InvariantCulture));
                builder.AppendLine();
            }

            txtPoints.Text = builder.ToString().TrimEnd();
            txtPoints.SelectionStart = txtPoints.TextLength;
        }

        public IReadOnlyList<DataPoint> Points
        {
            get { return _points; }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            List<DataPoint> parsed;
            string error;

            if (!TryParsePoints(out parsed, out error))
            {
                MessageBox.Show(
                    this,
                    error,
                    "Проверка ручного ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPoints.Focus();
                return;
            }

            _points.Clear();
            _points.AddRange(parsed);

            DialogResult = DialogResult.OK;
            Close();
        }

        private bool TryParsePoints(out List<DataPoint> points, out string error)
        {
            points = new List<DataPoint>();
            error = null;

            string[] lines = txtPoints.Text
                .Replace("\r\n", "\n")
                .Replace('\r', '\n')
                .Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();

                if (line.Length == 0)
                {
                    continue;
                }

                string[] tokens;

                if (line.IndexOf(';') >= 0 || line.IndexOf('\t') >= 0)
                {
                    tokens = line.Split(new[] { ';', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                }
                else if (line.IndexOf(' ') >= 0)
                {
                    tokens = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                }
                else
                {
                    tokens = new[] { line };
                }

                if (tokens.Length != 2)
                {
                    error = string.Format(
                        "Строка {0}: нужно ровно два числа — X и Y.\r\n" +
                        "Примеры корректной строки: 1.5; 2.5   или   1,5 2,5\r\n" +
                        "Лишние значения, буквы и пробелы внутри числа недопустимы.",
                        i + 1);
                    return false;
                }

                double x;
                double y;

                if (!NumberParser.TryParseStrict(tokens[0].Trim(), out x))
                {
                    error = string.Format(
                        "Строка {0}: значение X «{1}» недопустимо.\r\n" +
                        "Можно вводить только цифры, знак минус и один разделитель — точку или запятую. " +
                        "Например: -12.5, 3,75, 0.",
                        i + 1,
                        tokens[0].Trim());
                    return false;
                }

                if (!NumberParser.TryParseStrict(tokens[1].Trim(), out y))
                {
                    error = string.Format(
                        "Строка {0}: значение Y «{1}» недопустимо.\r\n" +
                        "Можно вводить только цифры, знак минус и один разделитель — точку или запятую. " +
                        "Например: -12.5, 3,75, 0.",
                        i + 1,
                        tokens[1].Trim());
                    return false;
                }

                points.Add(new DataPoint(x, y));
            }

            if (points.Count == 0)
            {
                error = "Не введено ни одной точки. Добавьте хотя бы две строки с X и Y.";
                return false;
            }

            if (points.Count < 2)
            {
                error = "Для расчёта требуется не менее двух точек.";
                return false;
            }

            return true;
        }
    }
}
