using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonOpenHistory_Click(object sender, EventArgs e)
        {
            int partnerId = (int)numericPartnerId.Value;
            using (var f = new PartnerSalesHistoryForm(partnerId))
            {
                f.ShowDialog(this);
            }
        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textA.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var a) ||
                !double.TryParse(textB.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var b))
            {
                MessageBox.Show("Введите корректные параметры A и B (вещественные, > 0)");
                return;
            }
            int result = ProductionCalculator.CalculateRequiredMaterial(
                (int)numericProdType.Value,
                (int)numericMatType.Value,
                (int)numericQty.Value,
                a,
                b);
            labelResult.Text = result >= 0 ? ("Нужно материала: " + result) : "Ошибка входных данных/справочников";
        }
    }
}
