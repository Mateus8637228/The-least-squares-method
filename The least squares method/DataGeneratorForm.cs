using System;
using System.Windows.Forms;
using The_least_squares_method.Services;

namespace The_least_squares_method
{
    public partial class DataGeneratorForm : Form
    {
        public DataGeneratorForm()
        {
            InitializeComponent();
            cmbTrend.SelectedIndex = 0;
        }

        public DataGenerationOptions Options
        {
            get
            {
                return new DataGenerationOptions
                {
                    PointCount = (int)numCount.Value,
                    XMin = (double)numXMin.Value,
                    XMax = (double)numXMax.Value,
                    NoiseLevel = (double)numNoise.Value,
                    Trend = cmbTrend.SelectedIndex == 1 ? TrendType.Quadratic : TrendType.Linear
                };
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (numXMax.Value <= numXMin.Value)
            {
                MessageBox.Show(
                    this,
                    "Значение Xmax должно быть больше Xmin.",
                    "Проверка параметров",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                numXMax.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
