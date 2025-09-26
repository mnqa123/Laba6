using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
	public partial class ProductionCalculatorForm : Form
	{
		public ProductionCalculatorForm(){ InitializeComponent(); this.Load += ProductionCalculatorForm_Load; }

		private void ProductionCalculatorForm_Load(object sender, EventArgs e)
		{
			LoadProducts();
			LoadMaterials();
		}

		private void LoadProducts()
		{
			try
			{
				using (var conn = Db.Open())
				using (var cmd = new SqlCommand("SELECT ID_продукции, Наименование FROM dbo.[Продукция] ORDER BY Наименование", conn))
				{
					var dt = new DataTable(); new SqlDataAdapter(cmd).Fill(dt);
					comboProdType.DisplayMember = "Наименование"; comboProdType.ValueMember = "ID_продукции"; comboProdType.DataSource = dt;
				}
			}
			catch (Exception ex) { MessageBox.Show("Ошибка загрузки продукции: " + ex.Message); }
		}

		private void LoadMaterials()
		{
			try
			{
				using (var conn = Db.Open())
				using (var cmd = new SqlCommand("SELECT ID_материала, Наименование FROM dbo.[Материалы] ORDER BY Наименование", conn))
				{
					var dt = new DataTable(); new SqlDataAdapter(cmd).Fill(dt);
					comboMatType.DisplayMember = "Наименование"; comboMatType.ValueMember = "ID_материала"; comboMatType.DataSource = dt;
				}
			}
			catch (Exception ex) { MessageBox.Show("Ошибка загрузки материалов: " + ex.Message); }
		}

		private void buttonCalc_Click(object sender, EventArgs e)
		{
			// В этой версии берём коэффициент и процент брака вручную из числовых полей numA/numB? Нет — numA/numB это параметры.
			// Для согласованности добавим два ввода коэфф. и процента через InputBox-подобные окна.
			double coeff = AskDouble("Коэффициент типа продукции", 1.0);
			double waste = AskDouble("Процент брака материала", 0.0);
			if (coeff <= 0 || waste < 0) { MessageBox.Show("Введите корректные значения коэффициента и процента брака."); return; }

			int result = ProductionCalculator.CalculateRequiredMaterialManual(
				(int)numQty.Value,
				(double)numA.Value,
				(double)numB.Value,
				coeff,
				waste);

			var prodName = (comboProdType.Text ?? "продукции").Trim();
			var matName = (comboMatType.Text ?? "материала").Trim();
			labelResult.Text = result >= 0
				? $"Для производства {numQty.Value} ед. '{prodName}' требуется {result} ед. материала '{matName}'"
				: "Ошибка входных данных";
		}

		private void buttonHelp_Click(object sender, EventArgs e)
		{
			MessageBox.Show("Формула: Кол-во материала = ceil( A * B * КОЭФФ * Кол-во_продукции * (1 + %брака/100) )\nA,B — параметры продукции.", "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		private double AskDouble(string title, double defaultValue)
		{
			using (var f = new Form())
			{
				f.Text = title; f.StartPosition = FormStartPosition.CenterParent; f.FormBorderStyle = FormBorderStyle.FixedDialog; f.Width = 320; f.Height = 150; f.MaximizeBox = false; f.MinimizeBox = false;
				var upDown = new NumericUpDown { DecimalPlaces = 2, Minimum = -1000000, Maximum = 1000000, Value = (decimal)defaultValue, Left = 16, Top = 20, Width = 270 };
				var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Left = 60, Top = 60, Width = 80 };
				var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Left = 160, Top = 60, Width = 80 };
				f.Controls.Add(upDown); f.Controls.Add(ok); f.Controls.Add(cancel); f.AcceptButton = ok; f.CancelButton = cancel;
				return f.ShowDialog(this) == DialogResult.OK ? (double)upDown.Value : defaultValue;
			}
		}
	}
}
