using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
	public enum AppRole
	{
		Admin,
		Manager,
		Partner
	}

	public partial class LoginForm : Form
	{
		public LoginForm()
		{
			InitializeComponent();
			textUser.Text = "Администратор";
			textPass.Text = "123";
		}

		private void buttonExit_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void buttonLogin_Click(object sender, EventArgs e)
		{
			var user = textUser.Text?.Trim();
			var pass = textPass.Text?.Trim();

			if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
			{
				MessageBox.Show("Введите имя пользователя и пароль");
				return;
			}

			// Проверка пароля (123 для всех ролей)
			if (pass != "123")
			{
				MessageBox.Show("Неверный пароль");
				return;
			}

			AppRole role;
			if (string.Equals(user, "Администратор", StringComparison.OrdinalIgnoreCase)) 
				role = AppRole.Admin;
			else if (string.Equals(user, "Менеджер", StringComparison.OrdinalIgnoreCase)) 
				role = AppRole.Manager;
			else if (string.Equals(user, "Партнёр", StringComparison.OrdinalIgnoreCase) || 
					 string.Equals(user, "Партнер", StringComparison.OrdinalIgnoreCase)) 
				role = AppRole.Partner;
			else
			{
				MessageBox.Show("Неверное имя пользователя. Доступные роли: Администратор, Менеджер, Партнёр");
				return;
			}

			Hide();
			using (var f = new PartnersForm(role, user))
			{
				f.ShowDialog(this);
			}
			Show();
		}
	}
}
