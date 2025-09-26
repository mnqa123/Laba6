using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
	public partial class PartnersForm : Form
	{
		private readonly AppRole _role;
		private readonly string _userName;

		public PartnersForm(AppRole role, string userName)
		{
			_role = role;
			_userName = userName;
			InitializeComponent();
			this.Load += PartnersForm_Load;
		}

		private void PartnersForm_Load(object sender, EventArgs e)
		{
			labelUser.Text = _userName + " (" + _role.ToString() + ")";
			ApplyRolePermissions();
			LoadPartners();
		}

		private void ApplyRolePermissions()
		{
			// Администратор: полный доступ
			if (_role == AppRole.Admin)
			{
				btnAdd.Enabled = true;
				btnEdit.Enabled = true;
				btnDelete.Enabled = true;
				btnHistory.Enabled = true;
				btnCalc.Enabled = true;
			}
			// Менеджер: добавление/редактирование, просмотр истории, калькулятор (без удаления)
			else if (_role == AppRole.Manager)
			{
				btnAdd.Enabled = true;
				btnEdit.Enabled = true;
				btnDelete.Enabled = false;
				btnHistory.Enabled = true;
				btnCalc.Enabled = true;
			}
			// Партнёр: только просмотр списка и истории продаж
			else if (_role == AppRole.Partner)
			{
				btnAdd.Enabled = false;
				btnEdit.Enabled = false;
				btnDelete.Enabled = false;
				btnHistory.Enabled = true;
				btnCalc.Enabled = false;
			}
		}

		private void LoadPartners()
		{
			try
			{
				using (var conn = Db.Open())
				using (var cmd = new SqlCommand(@"SELECT ID_партнера, Название_компании AS [Название компании], Тип_партнера AS [Тип партнёра], Рейтинг, Телефон, Email FROM dbo.[Партнеры] ORDER BY Название_компании", conn))
				{
					var dt = new DataTable();
					new SqlDataAdapter(cmd).Fill(dt);
					grid.DataSource = dt;
					grid.Columns["ID_партнера"].Visible = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Не удалось загрузить партнёров: " + ex.Message);
			}
		}

		private int? GetSelectedPartnerId()
		{
			if (grid.CurrentRow == null) return null;
			var val = grid.CurrentRow.Cells["ID_партнера"].Value;
			return val == null ? (int?)null : Convert.ToInt32(val);
		}

		private string GetSelectedPartnerName()
		{
			if (grid.CurrentRow == null) return string.Empty;
			return Convert.ToString(grid.CurrentRow.Cells["Название компании"].Value);
		}

		private void btnHistory_Click(object sender, EventArgs e)
		{
			var id = GetSelectedPartnerId();
			if (id == null) return;
			using (var f = new PartnerSalesHistoryForm(id.Value))
			{
				f.Text = "История продаж - " + GetSelectedPartnerName();
				f.ShowDialog(this);
			}
		}

		private void btnCalc_Click(object sender, EventArgs e)
		{
			using (var f = new ProductionCalculatorForm())
			{
				f.ShowDialog(this);
			}
		}

		private void btnExit_Click(object sender, EventArgs e)
		{
			var res = MessageBox.Show("Вы уверены, что хотите выйти из системы?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (res == DialogResult.Yes) Close();
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			using (var f = new PartnerEditForm())
			{
				if (f.ShowDialog(this) == DialogResult.OK) LoadPartners();
			}
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			var id = GetSelectedPartnerId();
			if (id == null) return;
			using (var f = new PartnerEditForm(id.Value))
			{
				if (f.ShowDialog(this) == DialogResult.OK) LoadPartners();
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			var id = GetSelectedPartnerId();
			if (id == null) return;
			if (MessageBox.Show("Удалить выбранного партнёра?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
			try
			{
				using (var conn = Db.Open())
				using (var cmd = new SqlCommand("DELETE FROM dbo.[Партнеры] WHERE ID_партнера = @id", conn))
				{
					cmd.Parameters.AddWithValue("@id", id.Value);
					cmd.ExecuteNonQuery();
				}
				LoadPartners();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка удаления: " + ex.Message);
			}
		}
	}
}
