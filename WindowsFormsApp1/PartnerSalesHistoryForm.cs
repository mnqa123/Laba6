using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
	public partial class PartnerSalesHistoryForm : Form
	{
		private readonly int _partnerId;
		private Button buttonExport;

		public PartnerSalesHistoryForm(int partnerId)
		{
			_partnerId = partnerId;
			InitializeComponent();
			this.Load += PartnerSalesHistoryForm_Load;
			buttonExport = new Button { Text = "Экспорт в CSV", Width = 140, Height = 32, Anchor = AnchorStyles.Bottom | AnchorStyles.Right, Left = this.ClientSize.Width - 160, Top = 10 };
			buttonExport.Click += ButtonExport_Click;
			this.Controls.Add(buttonExport);
		}

		private void PartnerSalesHistoryForm_Load(object sender, EventArgs e)
		{
			labelHeader.Text = "История продаж партнёра: " + GetPartnerName();
			LoadData();
		}

		private string GetPartnerName()
		{
			try
			{
				using (var conn = Db.Open())
				using (var cmd = new SqlCommand("SELECT Название_компании FROM dbo.[Партнеры] WHERE ID_партнера=@id", conn))
				{
					cmd.Parameters.AddWithValue("@id", _partnerId);
					var obj = cmd.ExecuteScalar();
					return obj == null ? ("ID=" + _partnerId) : Convert.ToString(obj);
				}
			}
			catch { return "ID=" + _partnerId; }
		}

		private void LoadData()
		{
			try
			{
				var cs = System.Configuration.ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
				using (var conn = new SqlConnection(cs))
				{
					conn.Open();
					int countForPartner = 0;
					using (var countCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.[История_продаж] WHERE ID_партнера=@partnerId", conn))
					{
						countCmd.Parameters.Add(new SqlParameter("@partnerId", SqlDbType.Int) { Value = _partnerId });
						countForPartner = Convert.ToInt32(countCmd.ExecuteScalar());
					}

					var table = new DataTable();
					if (countForPartner > 0)
					{
						using (var cmd = new SqlCommand(@"SELECT 
	p.Наименование AS [Наименование], 
	h.Количество AS [Количество], 
	h.Дата_продажи AS [ДатаПродажи], 
	h.Общая_сумма AS [Сумма]
FROM dbo.[История_продаж] h
JOIN dbo.[Продукция] p ON p.ID_продукции = h.ID_продукции
WHERE h.ID_партнера = @partnerId
ORDER BY h.Дата_продажи DESC", conn))
						{
							cmd.Parameters.Add(new SqlParameter("@partnerId", SqlDbType.Int) { Value = _partnerId });
							new SqlDataAdapter(cmd).Fill(table);
						}
					}
					else
					{
						// Диагностика: покажем все записи (без фильтра) — чтобы проверить наличие данных
						using (var cmdAll = new SqlCommand(@"SELECT 
	p.Наименование AS [Наименование], 
	h.Количество AS [Количество], 
	h.Дата_продажи AS [ДатаПродажи], 
	h.Общая_сумма AS [Сумма],
	h.ID_партнера
FROM dbo.[История_продаж] h
JOIN dbo.[Продукция] p ON p.ID_продукции = h.ID_продукции
ORDER BY h.Дата_продажи DESC", conn))
						{
							new SqlDataAdapter(cmdAll).Fill(table);
						}
						if (table.Rows.Count > 0)
						{
							MessageBox.Show("Для выбранного партнёра записи не найдены. Всего записей в истории: " + table.Rows.Count + ". Проверьте, что в колонке ID_партнера есть значение " + _partnerId + ".", "Информация");
						}
					}

					dataGridView.DataSource = table;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void ButtonExport_Click(object sender, EventArgs e)
		{
			if (dataGridView.DataSource is DataTable dt)
			{
				using (var sfd = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "history.csv" })
				{
					if (sfd.ShowDialog(this) != DialogResult.OK) return;
					var sb = new StringBuilder();
					for (int i = 0; i < dt.Columns.Count; i++)
					{
						sb.Append(dt.Columns[i].ColumnName);
						sb.Append(i == dt.Columns.Count - 1 ? '\n' : ';');
					}
					foreach (DataRow row in dt.Rows)
					{
						for (int i = 0; i < dt.Columns.Count; i++)
						{
							sb.Append(Convert.ToString(row[i]).Replace(";", ","));
							sb.Append(i == dt.Columns.Count - 1 ? '\n' : ';');
						}
					}
					File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
					MessageBox.Show("Экспорт завершён");
				}
			}
		}
	}
}
