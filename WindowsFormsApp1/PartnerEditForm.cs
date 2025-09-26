using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
	public partial class PartnerEditForm : Form
	{
		private readonly int? _partnerId;
		public PartnerEditForm(int? partnerId = null)
		{
			_partnerId = partnerId;
			InitializeComponent();
			if (_partnerId.HasValue) { labelTitle.Text = "Редактирование партнёра"; LoadPartner(); }
		}

		private void LoadPartner()
		{
			try
			{
				using (var conn = Db.Open())
				using (var cmd = new SqlCommand("SELECT Название_компании, Тип_партнера, Рейтинг, Юридический_адрес, ФИО_директора, Телефон, Email FROM dbo.[Партнеры] WHERE ID_партнера=@id", conn))
				{
					cmd.Parameters.AddWithValue("@id", _partnerId.Value);
					using (var r = cmd.ExecuteReader())
					{
						if (!r.Read()) return;
						textName.Text = Convert.ToString(r["Название_компании"]);
						textType.Text = r["Тип_партнера"] == DBNull.Value ? string.Empty : Convert.ToString(r["Тип_партнера"]);
						var ratingObj = r["Рейтинг"]; numericRating.Value = ratingObj == DBNull.Value ? 0 : Convert.ToDecimal(ratingObj);
						textAddress.Text = r["Юридический_адрес"] == DBNull.Value ? string.Empty : Convert.ToString(r["Юридический_адрес"]);
						textDirector.Text = r["ФИО_директора"] == DBNull.Value ? string.Empty : Convert.ToString(r["ФИО_директора"]);
						textPhone.Text = r["Телефон"] == DBNull.Value ? string.Empty : Convert.ToString(r["Телефон"]);
						textEmail.Text = r["Email"] == DBNull.Value ? string.Empty : Convert.ToString(r["Email"]);
					}
				}
			}
			catch (Exception ex) { MessageBox.Show("Ошибка загрузки: " + ex.Message); }
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(textName.Text) || string.IsNullOrWhiteSpace(textPhone.Text))
			{
				MessageBox.Show("Заполните обязательные поля: Наименование, Телефон");
				return;
			}
			try
			{
				using (var conn = Db.Open())
				{
					SqlCommand cmd;
					if (_partnerId.HasValue)
					{
						cmd = new SqlCommand(@"UPDATE dbo.[Партнеры]
SET Название_компании=@n, Тип_партнера=@t, Рейтинг=@r, Юридический_адрес=@a, ФИО_директора=@d, Телефон=@p, Email=@e
WHERE ID_партнера=@id", conn);
						cmd.Parameters.AddWithValue("@id", _partnerId.Value);
					}
					else
					{
						cmd = new SqlCommand(@"INSERT INTO dbo.[Партнеры](Название_компании, Тип_партнера, Рейтинг, Юридический_адрес, ФИО_директора, Телефон, Email)
VALUES(@n,@t,@r,@a,@d,@p,@e)", conn);
					}
					cmd.Parameters.AddWithValue("@n", textName.Text.Trim());
					cmd.Parameters.AddWithValue("@t", (object)textType.Text ?? DBNull.Value);
					cmd.Parameters.AddWithValue("@r", (int)numericRating.Value);
					cmd.Parameters.AddWithValue("@a", (object)textAddress.Text ?? DBNull.Value);
					cmd.Parameters.AddWithValue("@d", (object)textDirector.Text ?? DBNull.Value);
					cmd.Parameters.AddWithValue("@p", textPhone.Text.Trim());
					cmd.Parameters.AddWithValue("@e", (object)textEmail.Text ?? DBNull.Value);
					cmd.ExecuteNonQuery();
				}
				DialogResult = DialogResult.OK;
			}
			catch (Exception ex) { MessageBox.Show("Ошибка сохранения: " + ex.Message); }
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			DialogResult = DialogResult.Cancel;
		}
	}
}
