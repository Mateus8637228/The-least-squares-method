using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace The_least_squares_method
{
    public partial class GoogleSheetsImportForm : Form
    {
        public GoogleSheetsImportForm()
        {
            InitializeComponent();
        }

        public string Url
        {
            get { return txtUrl.Text.Trim(); }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string url = Url;

            if (url.Length == 0)
            {
                MessageBox.Show(
                    this,
                    "Вставьте ссылку на Google Таблицу.",
                    "Проверка ссылки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtUrl.Focus();
                return;
            }

            if (!Regex.IsMatch(url, @"docs\.google\.com/spreadsheets/d/[a-zA-Z0-9\-_]+", RegexOptions.IgnoreCase))
            {
                MessageBox.Show(
                    this,
                    "Ссылка не похожа на ссылку Google Таблиц.\r\n" +
                    "Ожидается вида: https://docs.google.com/spreadsheets/d/…/edit",
                    "Проверка ссылки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtUrl.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
